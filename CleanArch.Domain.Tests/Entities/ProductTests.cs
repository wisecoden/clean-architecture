using CleanArch.Domain.Entities;
using CleanArch.Domain.Validation;

namespace CleanArch.Domain.Tests.Entities
{
    public class ProductTests
    {
        [Fact]
        public void CreateProduct_WithValidParameters_ShouldSucceedAndTrimFields()
        {
            var product = new Product(10, "  Caderno  ", "  Caderno Capa Dura 200f  ", 19.90m);

            Assert.Equal(10, product.Id);
            Assert.Equal("Caderno", product.Name);
            Assert.Equal("Caderno Capa Dura 200f", product.Description);
            Assert.Equal(19.90m, product.Price);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-5.50)]
        [InlineData(100000.00)]
        public void CreateProduct_WithOutOfRangePrice_ShouldThrowDomainException(decimal invalidPrice)
        {
            Assert.Throws<DomainExceptionValidation>(
                () => new Product("Caderno", "Caderno Capa Dura", invalidPrice));
        }

        [Theory]
        [InlineData("", "Descrição válida")]
        [InlineData("AB", "Descrição válida")]
        [InlineData("Produto Válido", "ABCD")]
        public void CreateProduct_WithInvalidNameOrDescription_ShouldThrowDomainException(string name, string description)
        {
            Assert.Throws<DomainExceptionValidation>(
                () => new Product(name, description, 10.00m));
        }

        [Fact]
        public void SetCategories_WithDuplicateIds_ShouldDeduplicateCategories()
        {
            var product = new Product(1, "Caderno", "Caderno Capa Dura", 15.00m);

            product.SetCategories(new[] { 3, 2, 3 });

            Assert.Equal(2, product.ProductCategories.Count);
            Assert.Contains(product.ProductCategories, pc => pc.CategoryId == 3);
            Assert.Contains(product.ProductCategories, pc => pc.CategoryId == 2);
        }

        [Fact]
        public void SetCategories_WithInvalidCategoryId_ShouldThrowDomainException()
        {
            var product = new Product(1, "Caderno", "Caderno Capa Dura", 15.00m);

            Assert.Throws<DomainExceptionValidation>(() => product.SetCategories(new[] { 0 }));
        }
    }
}
