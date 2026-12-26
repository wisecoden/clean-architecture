using CleanArch.Domain.Entities;
using CleanArch.Domain.Pagination;

namespace CleanArch.Domain.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<(int TotalSales, decimal TotalRevenue, IReadOnlyList<Invoice> RecentInvoices)> GetSummaryAsync(
            string? userId = null,
            int recentLimit = 5);
        Task<IEnumerable<Invoice>> GetAllAsync();
        Task<IEnumerable<Invoice>> GetByUserIdAsync(string userId);
        Task<PagedResult<Invoice>> GetPagedAsync(InvoiceFilter filter);
        Task<Invoice?> GetByIdAsync(int id);
        Task AddAsync(Invoice invoice);
        Task DeleteAsync(Invoice invoice);
    }
}
