using CleanArch.Application.ViewModels;

namespace CleanArch.Application.Interfaces
{
    public interface IUserManagementService
    {
        Task<IEnumerable<UserAccountViewModel>> GetUsersAsync();
        Task<ServiceResultViewModel> CreateUserAsync(CreateUserViewModel model);
    }
}
