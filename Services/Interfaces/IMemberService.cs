using library.ViewModels.Member;
using System.Threading.Tasks;

namespace library.Services.Interfaces
{
    public interface IMemberService
    {
        Task<OverviewViewModel> GetOverviewAsync(int memberId, int roleId);
		Task<MyLoansViewModel> GetMyLoansAsync(int memberId, int roleId);
        Task<ReservationResult> ReserveAsync(int memberId, int bookId);
        Task<List<ReservationViewModel>> GetMyReservationsAsync(int memberId);
        Task<List<LoanViewModel>> GetBorrowingHistoriesAsync(int memberId);
        Task<UpdateProfileViewModel?> GetProfileAsync(int memberId);
        Task<UpdateResult> UpdateProfileAsync(int memberId, UpdateProfileViewModel vm);
        Task<UpdateResult> ChangePasswordAsync(int memberId, string currentPassword, string newPassword);

    }
}
