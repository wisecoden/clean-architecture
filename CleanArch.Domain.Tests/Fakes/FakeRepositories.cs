using CleanArch.Domain.Entities;
using CleanArch.Domain.Interfaces;
using CleanArch.Domain.Pagination;

namespace CleanArch.Domain.Tests.Fakes
{
    public sealed class FakeCurrentUserService : ICurrentUserService
    {
        public string? UserId { get; set; }
        public string? Email { get; set; }
        public bool IsAuthenticated => !string.IsNullOrWhiteSpace(UserId);
        public bool IsAdmin { get; set; }
    }

    public sealed class FakeCategoryRepository : ICategoryRepository
    {
        public List<Category> Categories { get; } = new();
        public HashSet<int> CategoriesWithProducts { get; } = new();
        private int _nextId = 1;

        public void Seed(params Category[] categories)
        {
            Categories.AddRange(categories);
            if (Categories.Count > 0)
                _nextId = Categories.Max(c => c.Id) + 1;
        }

        public Task<int> CountAsync() => Task.FromResult(Categories.Count);

        public Task<IEnumerable<Category>> GetAllAsync() =>
            Task.FromResult<IEnumerable<Category>>(Categories.OrderBy(c => c.Name).ToList());

        public Task<IEnumerable<(Category Category, int ProductCount)>> GetAllWithProductCountAsync() =>
            Task.FromResult<IEnumerable<(Category, int)>>(
                Categories.Select(c => (c, CategoriesWithProducts.Contains(c.Id) ? 1 : 0)).ToList());

        public Task<Category?> GetByIdAsync(int? id) =>
            Task.FromResult(id.HasValue ? Categories.FirstOrDefault(c => c.Id == id.Value) : null);

        public Task<bool> ExistsByNameAsync(string name, int? excludeId = null) =>
            Task.FromResult(Categories.Any(c =>
                string.Equals(c.Name, name.Trim(), StringComparison.OrdinalIgnoreCase) &&
                (!excludeId.HasValue || c.Id != excludeId.Value)));

        public Task<bool> HasProductsAsync(int categoryId) =>
            Task.FromResult(CategoriesWithProducts.Contains(categoryId));

        public Task AddAsync(Category category)
        {
            var stored = new Category(_nextId++, category.Name);
            Categories.Add(stored);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Category category) => Task.CompletedTask;

        public Task RemoveAsync(Category category)
        {
            Categories.Remove(category);
            return Task.CompletedTask;
        }
    }

    public sealed class FakeProductRepository : IProductRepository
    {
        public List<Product> Products { get; } = new();
        public HashSet<int> SoldProductIds { get; } = new();
        private int _nextId = 1;

        public void Seed(params Product[] products)
        {
            Products.AddRange(products);
            if (Products.Count > 0)
                _nextId = Products.Max(p => p.Id) + 1;
        }

        public Task<int> CountAsync() => Task.FromResult(Products.Count);

        public Task<IEnumerable<Product>> GetProductsAsync() =>
            Task.FromResult<IEnumerable<Product>>(Products.ToList());

        public Task<PagedResult<Product>> GetPagedAsync(ProductFilter filter)
        {
            var items = Products.ToList();
            return Task.FromResult(new PagedResult<Product>(items, items.Count, 1, filter.NormalizedPageSize));
        }

        public Task<IEnumerable<Product>> GetByIdsAsync(IEnumerable<int> ids)
        {
            var set = ids.ToHashSet();
            return Task.FromResult<IEnumerable<Product>>(Products.Where(p => set.Contains(p.Id)).ToList());
        }

        public Task<Product?> GetByIdAsync(int? id) =>
            Task.FromResult(id.HasValue ? Products.FirstOrDefault(p => p.Id == id.Value) : null);

        public Task<bool> HasSalesAsync(int productId) =>
            Task.FromResult(SoldProductIds.Contains(productId));

        public Task AddAsync(Product product)
        {
            var stored = new Product(_nextId++, product.Name, product.Description, product.Price);
            stored.SetCategories(product.ProductCategories.Select(pc => pc.CategoryId));
            Products.Add(stored);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Product product) => Task.CompletedTask;

        public Task RemoveAsync(Product product)
        {
            Products.Remove(product);
            return Task.CompletedTask;
        }
    }

    public sealed class FakeInvoiceRepository : IInvoiceRepository
    {
        public List<Invoice> Invoices { get; } = new();

        public Task<(int TotalSales, decimal TotalRevenue, IReadOnlyList<Invoice> RecentInvoices)> GetSummaryAsync(
            string? userId = null,
            int recentLimit = 5)
        {
            IEnumerable<Invoice> query = Invoices;
            if (!string.IsNullOrWhiteSpace(userId))
                query = query.Where(i => i.UserId == userId);

            var list = query.OrderByDescending(i => i.CreatedAt).ToList();
            return Task.FromResult<(int, decimal, IReadOnlyList<Invoice>)>((
                list.Count,
                list.Sum(i => i.Total),
                list.Take(recentLimit).ToList()));
        }

        public Task<IEnumerable<Invoice>> GetAllAsync() =>
            Task.FromResult<IEnumerable<Invoice>>(Invoices.ToList());

        public Task<IEnumerable<Invoice>> GetByUserIdAsync(string userId) =>
            Task.FromResult<IEnumerable<Invoice>>(Invoices.Where(i => i.UserId == userId).ToList());

        public Task<PagedResult<Invoice>> GetPagedAsync(InvoiceFilter filter)
        {
            IEnumerable<Invoice> query = Invoices;
            if (!string.IsNullOrWhiteSpace(filter.UserId))
                query = query.Where(i => i.UserId == filter.UserId);
            if (!string.IsNullOrWhiteSpace(filter.SellerSearch))
                query = query.Where(i => i.SellerEmail.Contains(filter.SellerSearch));

            var list = query.ToList();
            return Task.FromResult(new PagedResult<Invoice>(list, list.Count, 1, filter.NormalizedPageSize));
        }

        public Task<Invoice?> GetByIdAsync(int id) =>
            Task.FromResult(Invoices.FirstOrDefault(i => i.Id == id));

        public Task AddAsync(Invoice invoice)
        {
            Invoices.Add(invoice);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Invoice invoice)
        {
            Invoices.Remove(invoice);
            return Task.CompletedTask;
        }
    }
}
