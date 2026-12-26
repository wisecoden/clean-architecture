using CleanArch.Domain.Entities;
using CleanArch.Domain.Interfaces;
using CleanArch.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Infra.Data.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> CountAsync()
        {
            return await _context.Categories.CountAsync();
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        public async Task<IEnumerable<(Category Category, int ProductCount)>> GetAllWithProductCountAsync()
        {
            var rows = await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .Select(c => new
                {
                    Category = c,
                    ProductCount = c.ProductCategories.Count()
                })
                .ToListAsync();

            return rows.Select(r => (r.Category, r.ProductCount)).ToList();
        }

        public async Task<Category?> GetByIdAsync(int? id)
        {
            if (id == null)
                return null;

            return await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id.Value);
        }

        public async Task<bool> ExistsByNameAsync(string name, int? excludeId = null)
        {
            var normalized = name.Trim();
            return await _context.Categories
                .AsNoTracking()
                .AnyAsync(c => c.Name == normalized && (!excludeId.HasValue || c.Id != excludeId.Value));
        }

        public async Task<bool> HasProductsAsync(int categoryId)
        {
            return await _context.ProductCategories
                .AnyAsync(pc => pc.CategoryId == categoryId);
        }

        public async Task AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category category)
        {
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task RemoveAsync(Category category)
        {
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}
