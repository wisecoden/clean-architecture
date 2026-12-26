using CleanArch.Domain.Validation;

namespace CleanArch.Domain.Entities
{
    public sealed class Invoice
    {
        public int Id { get; private set; }
        public string UserId { get; private set; } = string.Empty;
        public string SellerEmail { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }
        public decimal Total { get; private set; }

        public ICollection<InvoiceProduct> InvoiceProducts { get; private set; } = new List<InvoiceProduct>();

        private Invoice()
        {
        }

        public Invoice(
            string userId,
            string sellerEmail,
            IEnumerable<(int ProductId, int Quantity, decimal UnitPrice)> items,
            DateTime? createdAt = null)
        {
            DomainExceptionValidation.When(
                string.IsNullOrWhiteSpace(userId),
                "O identificador do vendedor é obrigatório.");

            DomainExceptionValidation.When(
                string.IsNullOrWhiteSpace(sellerEmail),
                "O e-mail do vendedor é obrigatório.");

            DomainExceptionValidation.When(
                items == null,
                "Os itens da venda são obrigatórios.");

            UserId = userId.Trim();
            SellerEmail = sellerEmail.Trim();
            CreatedAt = createdAt ?? DateTime.Now;

            var byProduct = new Dictionary<int, InvoiceProduct>();
            foreach (var (productId, quantity, unitPrice) in items!)
            {
                if (byProduct.TryGetValue(productId, out var existing))
                {
                    existing.AddQuantity(quantity);
                }
                else
                {
                    var item = new InvoiceProduct(productId, quantity, unitPrice);
                    byProduct[productId] = item;
                    InvoiceProducts.Add(item);
                }
            }

            DomainExceptionValidation.When(
                InvoiceProducts.Count == 0,
                "Selecione pelo menos um produto com quantidade válida.");

            Total = InvoiceProducts.Sum(ip => ip.Subtotal);
        }
    }
}
