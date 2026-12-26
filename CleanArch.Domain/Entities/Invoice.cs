namespace CleanArch.Domain.Entities
{
    public class Invoice
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string SellerEmail { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public decimal Total { get; set; }

        public ICollection<InvoiceProduct> InvoiceProducts { get; set; } = new List<InvoiceProduct>();
    }
}
