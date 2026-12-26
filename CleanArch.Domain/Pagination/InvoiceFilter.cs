namespace CleanArch.Domain.Pagination
{
    public class InvoiceFilter
    {
        public string? UserId { get; set; }
        public string? SellerSearch { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 5;

        public int NormalizedPageNumber => PageNumber < 1 ? 1 : PageNumber;
        public int NormalizedPageSize => PageSize < 1 ? 5 : (PageSize > 50 ? 50 : PageSize);
    }
}
