using CleanArch.Domain.Entities;
using CleanArch.Domain.Interfaces;
using CleanArch.Domain.Pagination;
using CleanArch.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Infra.Data.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly ApplicationDbContext _context;

        public InvoiceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<(int TotalSales, decimal TotalRevenue, IReadOnlyList<Invoice> RecentInvoices)> GetSummaryAsync(
            string? userId = null,
            int recentLimit = 5)
        {
            IQueryable<Invoice> query = _context.Invoices.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(userId))
            {
                query = query.Where(i => i.UserId == userId);
            }

            var totalSales = await query.CountAsync();
            var totalRevenue = totalSales == 0
                ? 0m
                : (await query.SumAsync(i => (decimal?)i.Total)) ?? 0m;

            var recentInvoices = await query
                .OrderByDescending(i => i.CreatedAt)
                .Take(recentLimit)
                .Include(i => i.InvoiceProducts)
                    .ThenInclude(ip => ip.Product)
                .AsSplitQuery()
                .ToListAsync();

            return (totalSales, totalRevenue, recentInvoices);
        }

        public async Task<IEnumerable<Invoice>> GetAllAsync()
        {
            return await _context.Invoices
                .AsNoTracking()
                .Include(i => i.InvoiceProducts)
                    .ThenInclude(ip => ip.Product)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Invoice>> GetByUserIdAsync(string userId)
        {
            return await _context.Invoices
                .AsNoTracking()
                .Where(i => i.UserId == userId)
                .Include(i => i.InvoiceProducts)
                    .ThenInclude(ip => ip.Product)
                .OrderByDescending(i => i.CreatedAt)
                .ToListAsync();
        }

        public async Task<PagedResult<Invoice>> GetPagedAsync(InvoiceFilter filter)
        {
            var page = filter.NormalizedPageNumber;
            var pageSize = filter.NormalizedPageSize;

            IQueryable<Invoice> query = _context.Invoices.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.UserId))
            {
                query = query.Where(i => i.UserId == filter.UserId);
            }

            if (!string.IsNullOrWhiteSpace(filter.SellerSearch))
            {
                var sellerTerm = filter.SellerSearch.Trim();
                query = query.Where(i => i.SellerEmail.Contains(sellerTerm));
            }

            if (filter.StartDate.HasValue)
            {
                var start = filter.StartDate.Value.Date;
                query = query.Where(i => i.CreatedAt >= start);
            }

            if (filter.EndDate.HasValue)
            {
                var endExclusive = filter.EndDate.Value.Date.AddDays(1);
                query = query.Where(i => i.CreatedAt < endExclusive);
            }

            var totalCount = await query.CountAsync();
            var totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling((double)totalCount / pageSize);
            if (page > totalPages)
                page = totalPages;

            var items = await query
                .OrderByDescending(i => i.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(i => i.InvoiceProducts)
                    .ThenInclude(ip => ip.Product)
                .AsSplitQuery()
                .ToListAsync();

            return new PagedResult<Invoice>(items, totalCount, page, pageSize);
        }

        public async Task<Invoice?> GetByIdAsync(int id)
        {
            return await _context.Invoices
                .Include(i => i.InvoiceProducts)
                    .ThenInclude(ip => ip.Product)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task AddAsync(Invoice invoice)
        {
            await _context.Invoices.AddAsync(invoice);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Invoice invoice)
        {
            _context.Invoices.Remove(invoice);
            await _context.SaveChangesAsync();
        }
    }
}
