using CleanArch.Domain.Entities;
using CleanArch.Domain.Pagination;

namespace CleanArch.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<int> CountAsync();
        Task<IEnumerable<Product>> GetProductsAsync();
        Task<PagedResult<Product>> GetPagedAsync(ProductFilter filter);
        Task<IEnumerable<Product>> GetByIdsAsync(IEnumerable<int> ids);
        Task<Product?> GetByIdAsync(int? id);
        Task<bool> HasSalesAsync(int productId);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task RemoveAsync(Product product);
    }
}
