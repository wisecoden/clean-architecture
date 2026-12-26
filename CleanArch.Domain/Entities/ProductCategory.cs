using CleanArch.Domain.Validation;

namespace CleanArch.Domain.Entities
{
    public sealed class ProductCategory
    {
        public int ProductId { get; private set; }
        public Product Product { get; private set; } = null!;

        public int CategoryId { get; private set; }
        public Category Category { get; private set; } = null!;

        private ProductCategory()
        {
        }

        public ProductCategory(int productId, int categoryId)
        {
            DomainExceptionValidation.When(productId < 0, "Id do produto inválido.");
            DomainExceptionValidation.When(categoryId <= 0, "Id da categoria inválido.");

            ProductId = productId;
            CategoryId = categoryId;
        }
    }
}
