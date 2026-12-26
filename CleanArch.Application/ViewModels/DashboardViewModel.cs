namespace CleanArch.Application.ViewModels
{
    public class DashboardViewModel
    {
        public bool IsAdmin { get; set; }
        public int TotalSales { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageTicket => TotalSales > 0 ? TotalRevenue / TotalSales : 0m;
        public int TotalProducts { get; set; }
        public int TotalCategories { get; set; }
        public IReadOnlyList<InvoiceViewModel> RecentSales { get; set; } = Array.Empty<InvoiceViewModel>();
    }
}
