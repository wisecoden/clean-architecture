namespace CleanArch.Domain.Pagination
{
    public class ProductFilter
    {
        public string? SearchTerm { get; set; }
        public int? CategoryId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 8;

        public int NormalizedPageNumber => PageNumber < 1 ? 1 : PageNumber;
        public int NormalizedPageSize => PageSize < 1 ? 8 : (PageSize > 50 ? 50 : PageSize);
    }
}
