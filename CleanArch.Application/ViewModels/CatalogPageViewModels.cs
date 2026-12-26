using CleanArch.Domain.Pagination;

namespace CleanArch.Application.ViewModels
{
    public class ProductIndexViewModel
    {
        public PagedResult<ProductViewModel> Products { get; set; } =
            new(Array.Empty<ProductViewModel>(), 0, 1, 8);

        public string? SearchTerm { get; set; }

        public int? CategoryId { get; set; }

        public IReadOnlyList<CategoryViewModel> Categories { get; set; } =
            Array.Empty<CategoryViewModel>();

        public bool HasActiveFilters =>
            !string.IsNullOrWhiteSpace(SearchTerm) || CategoryId.HasValue;
    }

    public class InvoiceIndexViewModel
    {
        public PagedResult<InvoiceViewModel> Invoices { get; set; } =
            new(Array.Empty<InvoiceViewModel>(), 0, 1, 5);

        public string? SellerSearch { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public bool HasActiveFilters =>
            !string.IsNullOrWhiteSpace(SellerSearch) || StartDate.HasValue || EndDate.HasValue;
    }
}
