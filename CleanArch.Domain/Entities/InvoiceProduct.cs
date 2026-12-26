using CleanArch.Domain.Validation;

namespace CleanArch.Domain.Entities
{
    public sealed class InvoiceProduct
    {
        public int Id { get; private set; }
        public int InvoiceId { get; private set; }
        public Invoice Invoice { get; private set; } = null!;

        public int ProductId { get; private set; }
        public Product Product { get; private set; } = null!;

        public int Quantity { get; private set; }
        public decimal Price { get; private set; }

        public decimal Subtotal => Quantity * Price;

        private InvoiceProduct()
        {
        }

        public InvoiceProduct(int productId, int quantity, decimal unitPrice)
        {
            DomainExceptionValidation.When(productId <= 0, "Produto inválido no item da venda.");
            DomainExceptionValidation.When(quantity <= 0, "A quantidade do item deve ser maior que zero.");
            DomainExceptionValidation.When(unitPrice <= 0, "O preço unitário do item deve ser maior que zero.");

            ProductId = productId;
            Quantity = quantity;
            Price = unitPrice;
        }

        internal void AddQuantity(int additionalQuantity)
        {
            DomainExceptionValidation.When(additionalQuantity <= 0, "A quantidade adicional deve ser maior que zero.");
            Quantity += additionalQuantity;
        }
    }
}
