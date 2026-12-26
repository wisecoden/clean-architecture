using CleanArch.Application.ViewModels;

namespace CleanArch.Application.Interfaces
{
    public interface IProductService
    {
        Task<IEnumerable<ProductViewModel>> GetProductsAsync();
        Task<ProductViewModel?> GetByIdAsync(int? id);
        Task AddAsync(ProductViewModel product);
        Task<ServiceResultViewModel> UpdateAsync(ProductViewModel product);
        Task<ServiceResultViewModel> RemoveAsync(int? id);
    }
}
