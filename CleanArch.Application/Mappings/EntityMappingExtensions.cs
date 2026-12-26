using CleanArch.Application.ViewModels;
using CleanArch.Domain.Entities;

namespace CleanArch.Application.Mappings
{
    public static class EntityMappingExtensions
    {
        public static CategoryViewModel ToViewModel(this Category category, int productCount = 0)
        {
            return new CategoryViewModel
            {
                Id = category.Id,
                Name = category.Name,
                ProductCount = productCount
            };
        }

        public static Category ToEntity(this CategoryViewModel viewModel)
        {
            return viewModel.Id > 0
                ? new Category(viewModel.Id, viewModel.Name)
                : new Category(viewModel.Name);
        }

        public static ProductViewModel ToViewModel(this Product product)
        {
            var categories = product.ProductCategories?
                .Where(pc => pc.Category != null)
                .OrderBy(pc => pc.Category.Name)
                .ToList() ?? new List<ProductCategory>();

            return new ProductViewModel
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryIds = product.ProductCategories?.Select(pc => pc.CategoryId).ToList() ?? new List<int>(),
                CategoryNames = categories.Select(pc => pc.Category.Name).ToList()
            };
        }

        public static Product ToEntity(this ProductViewModel viewModel, IEnumerable<int>? validCategoryIds = null)
        {
            var product = viewModel.Id > 0
                ? new Product(viewModel.Id, viewModel.Name, viewModel.Description, viewModel.Price)
                : new Product(viewModel.Name, viewModel.Description, viewModel.Price);

            product.SetCategories(validCategoryIds);
            return product;
        }

        public static InvoiceViewModel ToViewModel(this Invoice invoice)
        {
            return new InvoiceViewModel
            {
                Id = invoice.Id,
                UserId = invoice.UserId,
                SellerEmail = invoice.SellerEmail,
                CreatedAt = invoice.CreatedAt,
                Total = invoice.Total,
                InvoiceProducts = invoice.InvoiceProducts?
                    .Select(ip => new InvoiceProductViewModel
                    {
                        Id = ip.Id,
                        ProductId = ip.ProductId,
                        Quantity = ip.Quantity,
                        Price = ip.Price,
                        ProductName = ip.Product?.Name ?? $"Produto ID {ip.ProductId}"
                    })
                    .ToList() ?? new List<InvoiceProductViewModel>()
            };
        }
    }
}
