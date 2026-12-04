using library.Data;
using library.Models;
using library.Services.Interfaces;
using library.ViewModels.Member;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Security.Claims;

namespace library.Services
{
    public class MemberService:IMemberService
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;
        public MemberService(AppDbContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<OverviewViewModel> GetOverviewAsync(int memberId, int roleId)
        {
       
            var now = DateTime.Now;           

            var maxRenewals = await _context.Policies.AsNoTracking()
                .Where(p => p.RoleId == roleId)
                .OrderBy(p => p.PolicyId)
                .Select(p => (int)p.MaxRenewals)
                .FirstOrDefaultAsync();           

            var loans = await _context.Loans.AsNoTracking()
                .Where(l => l.UserId == memberId
                            && l.ReturnedAt == null          
                            && l.Copy != null && l.Copy.Book != null)
                .OrderBy(l => l.DueAt)                   
                .Select(l => new LoanViewModel
                {
                    LoanId = l.LoanId,
                    CopyId = l.CopyId.Value,             
                    BookId = l.Copy!.Book!.BookId,
                    BookTitle = l.Copy.Book.Title,
                    CoverImage = l.Copy.Book.CoverImage,
                    BorrowedAt = l.BorrowedAt,
                    DueAt = l.DueAt,
                    RenewalsUsed = l.RenewalCount,
                    MaxRenewals = maxRenewals,
                    IsOverdue = l.DueAt < now
                })
                .ToListAsync();

            var fullName = await _context.Users.AsNoTracking()
                .Where(u => u.UserId == memberId)
                .Select(u => u.Name)                      
                .FirstOrDefaultAsync() ?? "";

            var reservations = await _context.Reservations.AsNoTracking()
                .CountAsync(r => r.UserId == memberId && r.Stat == "Ready");   

            return new OverviewViewModel
            {
                MemberId = memberId,
                FullName = fullName,
                ActiveLoans = loans.Count,
                OverdueLoans = loans.Count(l => l.IsOverdue),    
                ActiveReservations = reservations,
                Loans = loans
            };
        }
    
        public async Task<MyLoansViewModel> GetMyLoansAsync(int memberId, int roleId)
        {
			var now = DateTime.Now;

			var maxRenewals = await _context.Policies.AsNoTracking()
				.Where(p => p.RoleId == roleId)
				.OrderBy(p => p.PolicyId)
				.Select(p => (int)p.MaxRenewals)
				.FirstOrDefaultAsync();

			var loans = await _context.Loans.AsNoTracking()
				.Where(l => l.UserId == memberId
							&& l.ReturnedAt == null
							&& l.Copy != null && l.Copy.Book != null)
				.OrderBy(l => l.DueAt)
				.Select(l => new LoanViewModel
				{
					LoanId = l.LoanId,
					CopyId = l.CopyId.Value,
					BookId = l.Copy!.Book!.BookId,
					BookTitle = l.Copy.Book.Title,
					CoverImage = l.Copy.Book.CoverImage,
					BorrowedAt = l.BorrowedAt,
					DueAt = l.DueAt,
					RenewalsUsed = l.RenewalCount,
					MaxRenewals = maxRenewals,
					IsOverdue = l.DueAt < now
				})
				.ToListAsync();

			var fullName = await _context.Users.AsNoTracking()
				.Where(u => u.UserId == memberId)
				.Select(u => u.Name)
				.FirstOrDefaultAsync() ?? "";

			return new MyLoansViewModel
			{
				FullName=fullName,
                MemberId=memberId,
                Loans=loans
			};
		}

        public async Task<ReservationResult> ReserveAsync(int memberId, int bookId)
        {
            var now = DateTime.Now;

            var member = await _context.Users.AsNoTracking()
                .Where(u => u.UserId == memberId)
                .Select(u => new { u.Stat, u.RoleId })
                .FirstOrDefaultAsync();
            if (member == null || member.Stat != "Active")
                return ReservationResult.Fail("Your account cannot place reservations.");

            var title = await _context.Books.AsNoTracking()
                .Where(b => b.BookId == bookId).Select(b => b.Title).FirstOrDefaultAsync();
            if (title == null)
                return ReservationResult.Fail("That book does not exist.");

            var alreadyPending = await _context.Reservations.AsNoTracking().AnyAsync(r =>
                r.UserId == memberId && r.BookId == bookId && r.Stat == ReservationStatus.Pending);
            if (alreadyPending)
                return ReservationResult.Fail($"You already have a pending reservation for \"{title}\".");

            var holdDays = await _context.Policies.AsNoTracking()
                .Where(p => p.RoleId == member.RoleId)
                .OrderBy(p => p.PolicyId)
                .Select(p => (int)p.ReservationHoldDays)
                .FirstOrDefaultAsync();
            if (holdDays <= 0)
                return ReservationResult.Fail("Reservations are not available for your membership type.");

            var expires = now.AddDays(holdDays);
            _context.Reservations.Add(new Reservation
            {
                UserId = memberId,
                BookId = bookId,
                ReservedAt = now,
                ExpiresAt = expires,
                Stat = ReservationStatus.Pending
            });

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateException)      // the unique index caught a simultaneous duplicate
            {
                return ReservationResult.Fail($"You already have a pending reservation for \"{title}\".");
            }

            return ReservationResult.Ok(
                $"\"{title}\" is reserved until {expires.ToString("dd MMM yyyy", CultureInfo.InvariantCulture)}. A librarian will confirm it.");
        }

        public async Task<List<ReservationViewModel>> GetMyReservationsAsync(int memberId)
        {
            var now = DateTime.Now;

            var rows = await _context.Reservations.AsNoTracking()
                .Where(r => r.UserId == memberId)
                .OrderByDescending(r => r.ReservedAt)
                .ThenByDescending(r => r.ReservationId)
                .Select(r => new ReservationViewModel
                {
                    ReservationId = r.ReservationId,
                    BookId = r.BookId ?? 0,
                    BookTitle = r.Book != null ? r.Book.Title : "Removed title",
                    ReservedAt = r.ReservedAt,
                    ExpiresAt = r.ExpiresAt,
                    CopyId = r.FullfilledCopyId,
                    Status = r.Stat
                })
                .ToListAsync();

            foreach (var row in rows)
                row.StatusLabel = ToLabel(row.Status, row.ExpiresAt, now);

            return rows;
        }

        private static string ToLabel(string stat, DateTime expiresAt, DateTime now) => stat switch
        {
            ReservationStatus.Pending or ReservationStatus.Ready when expiresAt < now => "Expired",
            ReservationStatus.Pending => "Pending",
            ReservationStatus.Ready => "Ready to take",
            ReservationStatus.Expired => "Expired",
            ReservationStatus.Fulfilled => "Fulfilled",
            ReservationStatus.Canceled =>"Canceled",
            ReservationStatus.Rejected => "Rejected",
            _ => stat
        };


        public async Task<List<LoanViewModel>> GetBorrowingHistoriesAsync(int memberId)
        {
            var now = DateTime.Now;

            return await _context.Loans.AsNoTracking()
                .Where(l => l.UserId == memberId)
                .OrderByDescending(l => l.BorrowedAt)
                .ThenByDescending(l => l.LoanId)
                .Select(l => new LoanViewModel
                {
                    LoanId = l.LoanId,
                    CopyId = l.CopyId ?? 0,
                    BookId = l.Copy != null ? (l.Copy.BookId ?? 0) : 0,
                    BookTitle = l.Copy != null && l.Copy.Book != null ? l.Copy.Book.Title : "Removed title",
                    BorrowedAt = l.BorrowedAt,
                    DueAt = l.DueAt,
                    ReturnedAt = l.ReturnedAt,
                    RenewalsUsed = l.RenewalCount,
                    IsOverdue = l.ReturnedAt == null && l.DueAt < now
                })
                .ToListAsync();
        }

        public async Task<UpdateProfileViewModel?> GetProfileAsync(int memberId) =>
         await _context.Users.AsNoTracking()
             .Where(u => u.UserId == memberId)
             .Select(u => new UpdateProfileViewModel
             {
                 FullName = u.Name,
                 Username = u.UserName,
                 Email = u.Email,          
                 PhoneNumber = u.Phone     
             })
             .FirstOrDefaultAsync();
        
        public async Task<UpdateResult> UpdateProfileAsync(int memberId, UpdateProfileViewModel vm)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == memberId);   // tracked: EF writes only changed columns
            if (user == null) return UpdateResult.Fail("Account not found.");

            var username = vm.Username.Trim();
            var email = vm.Email.Trim();

            if (await _context.Users.AnyAsync(u => u.UserId != memberId && u.UserName == username))
                return UpdateResult.Fail("That username is already taken.");
            if (await _context.Users.AnyAsync(u => u.UserId != memberId && u.Email == email))
                return UpdateResult.Fail("That email is already registered.");

            user.UserName = username;
            user.Name = vm.FullName.Trim();
            user.Email = email;
            user.Phone = vm.PhoneNumber.Trim();

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                return UpdateResult.Fail("That username or email is already in use.");   // two requests at the same moment
            }

            return UpdateResult.Ok("Profile updated.");
        }

        public async Task<UpdateResult> ChangePasswordAsync(int memberId, string currentPassword, string newPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == memberId);
            if (user == null) return UpdateResult.Fail("Account not found.");

            if (_passwordHasher.VerifyHashedPassword(user, user.PasswordHash, currentPassword)
                    == PasswordVerificationResult.Failed)
                return UpdateResult.Fail("Current password is incorrect.");

            if (currentPassword == newPassword)
                return UpdateResult.Fail("Choose a password that is different from the current one.");

            user.PasswordHash = _passwordHasher.HashPassword(user, newPassword);
            await _context.SaveChangesAsync();

            return UpdateResult.Ok("Password changed.");
        }
    }
}
