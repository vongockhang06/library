using library.Services.Interfaces;
using library.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using library.Models;
using library.ViewModels.Account;
namespace library.Services
{
    public class AuthService:IAuthService
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _hasher;
        public AuthService(AppDbContext context, IPasswordHasher<User> hasher)
        {
            _context = context;
            _hasher = hasher;
        }
        public async  Task<AuthResult> SignInAsync(string username, string password)
        {
            username = username.Trim();
            var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.UserName == username);
            if (user == null) return AuthResult.Fail("The username or password is incorrect");

            var hash = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (hash==PasswordVerificationResult.Failed)
               return AuthResult.Fail("The username or password is incorrect");

            if (user.Stat != "Active")
                return AuthResult.Fail("The user is not active");
            
            return AuthResult.Success(userid: user.UserId, roleid: user.RoleId.Value,
                    username: user.UserName);
        }
        
        public async Task<SignUpResult> SignUpAsync(SignUpViewModel vm)
        {
            vm.Username= vm.Username.Trim();
            bool userName= await _context.Users.AsNoTracking().AnyAsync(u => u.UserName == vm.Username);
            if (userName)
                return SignUpResult.Fail("The username is already taken");

            bool emailExists = await _context.Users.AsNoTracking().AnyAsync(u => u.Email == vm.Email);
            if (emailExists)
                return SignUpResult.Fail("The email is already taken");

            bool phoneExists = await _context.Users.AsNoTracking().AnyAsync(u => u.Phone==vm.PhoneNumber);
            if (phoneExists)
                return SignUpResult.Fail("The phone number is already taken");

            var user = new User
            {
                UserName = vm.Username,
                Email = vm.Email,
                Phone = vm.PhoneNumber,
                Name = vm.FullName,
                CreatedAt = DateTime.Now,
                Stat = "Active",
                RoleId = 3
            };
            user.PasswordHash= _hasher.HashPassword(user, vm.Password);
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return SignUpResult.Ok("Registration successful.");
        }
    }
}
