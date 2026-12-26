using CleanArch.Application.ViewModels;

namespace CleanArch.Application.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetDashboardAsync();
    }
}
