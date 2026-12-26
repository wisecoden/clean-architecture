using CleanArch.Domain.Entities;
using CleanArch.Domain.Validation;

namespace CleanArch.Domain.Tests.Entities
{
    public class InvoiceTests
    {
        [Fact]
        public void CreateInvoice_WithValidItems_ShouldCalculateTotalCorrectly()
        {
            var items = new[]
            {
                (ProductId: 1, Quantity: 2, UnitPrice: 18.90m),
                (ProductId: 2, Quantity: 3, UnitPrice: 3.50m)
            };

            var invoice = new Invoice("user-1", "vendedor@cleanarch.com", items);

            Assert.Equal("user-1", invoice.UserId);
            Assert.Equal("vendedor@cleanarch.com", invoice.SellerEmail);
            Assert.Equal(2, invoice.InvoiceProducts.Count);
            Assert.Equal(48.30m, invoice.Total);
        }

        [Fact]
        public void CreateInvoice_WithDuplicateProductIds_ShouldConsolidateQuantitiesAndTotal()
        {
            var items = new[]
            {
                (ProductId: 1, Quantity: 2, UnitPrice: 10.00m),
                (ProductId: 1, Quantity: 3, UnitPrice: 10.00m)
            };

            var invoice = new Invoice("user-1", "vendedor@cleanarch.com", items);

            var singleItem = Assert.Single(invoice.InvoiceProducts);
            Assert.Equal(5, singleItem.Quantity);
            Assert.Equal(50.00m, invoice.Total);
        }

        [Fact]
        public void CreateInvoice_WithEmptyItems_ShouldThrowDomainException()
        {
            var emptyItems = Array.Empty<(int ProductId, int Quantity, decimal UnitPrice)>();

            Assert.Throws<DomainExceptionValidation>(
                () => new Invoice("user-1", "vendedor@cleanarch.com", emptyItems));
        }

        [Theory]
        [InlineData("", "vendedor@cleanarch.com")]
        [InlineData("user-1", "")]
        public void CreateInvoice_WithoutSellerIdentity_ShouldThrowDomainException(string userId, string email)
        {
            var items = new[] { (ProductId: 1, Quantity: 1, UnitPrice: 10.00m) };

            Assert.Throws<DomainExceptionValidation>(
                () => new Invoice(userId, email, items));
        }

        [Theory]
        [InlineData(0, 1, 10.00)]
        [InlineData(1, 0, 10.00)]
        [InlineData(1, -2, 10.00)]
        [InlineData(1, 1, 0)]
        public void CreateInvoice_WithInvalidItemValues_ShouldThrowDomainException(
            int productId,
            int quantity,
            decimal unitPrice)
        {
            var items = new[] { (productId, quantity, unitPrice) };

            Assert.Throws<DomainExceptionValidation>(
                () => new Invoice("user-1", "vendedor@cleanarch.com", items));
        }
    }
}
