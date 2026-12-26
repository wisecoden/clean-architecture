using CleanArch.Application.Interfaces;
using CleanArch.Application.Mappings;
using CleanArch.Application.ViewModels;
using CleanArch.Domain.Interfaces;

namespace CleanArch.Application.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICurrentUserService _currentUserService;

        public DashboardService(
            IInvoiceRepository invoiceRepository,
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            ICurrentUserService currentUserService)
        {
            _invoiceRepository = invoiceRepository;
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _currentUserService = currentUserService;
        }

        public async Task<DashboardViewModel> GetDashboardAsync()
        {
            if (!_currentUserService.IsAuthenticated)
            {
                return new DashboardViewModel();
            }

            var isAdmin = _currentUserService.IsAdmin;
            var filterUserId = isAdmin ? null : _currentUserService.UserId;

            var (totalSales, totalRevenue, recentInvoices) =
                await _invoiceRepository.GetSummaryAsync(filterUserId, recentLimit: 5);

            var totalProducts = await _productRepository.CountAsync();
            var totalCategories = await _categoryRepository.CountAsync();

            return new DashboardViewModel
            {
                IsAdmin = isAdmin,
                TotalSales = totalSales,
                TotalRevenue = totalRevenue,
                TotalProducts = totalProducts,
                TotalCategories = totalCategories,
                RecentSales = recentInvoices.Select(i => i.ToViewModel()).ToList()
            };
        }
    }
}
