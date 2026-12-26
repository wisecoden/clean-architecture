using CleanArch.Domain.Entities;

namespace CleanArch.Domain.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<IEnumerable<Invoice>> GetAllAsync();
        Task<IEnumerable<Invoice>> GetByUserIdAsync(string userId);
        Task<Invoice?> GetByIdAsync(int id);
        Task AddAsync(Invoice invoice);
        Task DeleteAsync(Invoice invoice);
    }
}
