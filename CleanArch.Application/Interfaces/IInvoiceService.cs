using CleanArch.Application.ViewModels;

namespace CleanArch.Application.Interfaces
{
    public interface IInvoiceService
    {
        Task<IEnumerable<InvoiceViewModel>> GetAllAsync();
        Task<InvoiceViewModel?> GetByIdAsync(int id);
        Task<ServiceResultViewModel> CreateAsync(InvoiceViewModel invoiceViewModel);
        Task DeleteAsync(int id);
    }
}
