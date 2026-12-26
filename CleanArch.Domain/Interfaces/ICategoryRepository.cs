using CleanArch.Domain.Entities;

namespace CleanArch.Domain.Interfaces
{
    public interface ICategoryRepository
    {
        Task<int> CountAsync();
        Task<IEnumerable<Category>> GetAllAsync();
        Task<IEnumerable<(Category Category, int ProductCount)>> GetAllWithProductCountAsync();
        Task<Category?> GetByIdAsync(int? id);
        Task<bool> ExistsByNameAsync(string name, int? excludeId = null);
        Task<bool> HasProductsAsync(int categoryId);
        Task AddAsync(Category category);
        Task UpdateAsync(Category category);
        Task RemoveAsync(Category category);
    }
}
