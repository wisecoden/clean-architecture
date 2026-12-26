using CleanArch.Application.ViewModels;
using CleanArch.Domain.Pagination;

namespace CleanArch.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductViewModel>> GetProductsAsync();
        Task<PagedResult<ProductViewModel>> GetPagedAsync(ProductFilter filter);
        Task<ProductViewModel?> GetByIdAsync(int? id);
        Task<ServiceResultViewModel> AddAsync(ProductViewModel product);
        Task<ServiceResultViewModel> UpdateAsync(ProductViewModel product);
        Task<ServiceResultViewModel> RemoveAsync(int? id);
    }
}
