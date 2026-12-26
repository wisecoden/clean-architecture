using CleanArch.Application.ViewModels;
using CleanArch.Domain.Pagination;

namespace CleanArch.Application.Interfaces
{
    public interface IInvoiceService
    {
        Task<IEnumerable<InvoiceViewModel>> GetAllAsync();
        Task<PagedResult<InvoiceViewModel>> GetPagedAsync(InvoiceFilter filter);
        Task<InvoiceViewModel?> GetByIdAsync(int id);
        Task<ServiceResultViewModel> CreateAsync(InvoiceViewModel invoiceViewModel);
        Task DeleteAsync(int id);
    }
}
