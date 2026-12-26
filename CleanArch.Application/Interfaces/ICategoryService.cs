using CleanArch.Application.ViewModels;

namespace CleanArch.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryViewModel>> GetAllAsync();
        Task<CategoryViewModel?> GetByIdAsync(int? id);
        Task<ServiceResultViewModel> AddAsync(CategoryViewModel model);
        Task<ServiceResultViewModel> UpdateAsync(CategoryViewModel model);
        Task<ServiceResultViewModel> RemoveAsync(int? id);
    }
}
