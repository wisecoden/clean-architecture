using CleanArch.Application.Interfaces;
using CleanArch.Application.Mappings;
using CleanArch.Application.ViewModels;
using CleanArch.Domain.Entities;
using CleanArch.Domain.Interfaces;
using CleanArch.Domain.Pagination;

namespace CleanArch.Application.Services
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IProductRepository _productRepository;
        private readonly ICurrentUserService _currentUserService;

        public InvoiceService(
            IInvoiceRepository invoiceRepository,
            IProductRepository productRepository,
            ICurrentUserService currentUserService)
        {
            _invoiceRepository = invoiceRepository;
            _productRepository = productRepository;
            _currentUserService = currentUserService;
        }

        public async Task<IEnumerable<InvoiceViewModel>> GetAllAsync()
        {
            if (_currentUserService.IsAdmin)
            {
                var allInvoices = await _invoiceRepository.GetAllAsync();
                return allInvoices.Select(i => i.ToViewModel()).ToList();
            }

            var userId = _currentUserService.UserId;
            if (string.IsNullOrWhiteSpace(userId))
                return Enumerable.Empty<InvoiceViewModel>();

            var sellerInvoices = await _invoiceRepository.GetByUserIdAsync(userId);
            return sellerInvoices.Select(i => i.ToViewModel()).ToList();
        }

        public async Task<PagedResult<InvoiceViewModel>> GetPagedAsync(InvoiceFilter filter)
        {
            if (!_currentUserService.IsAdmin)
            {
                var userId = _currentUserService.UserId;
                if (string.IsNullOrWhiteSpace(userId))
                {
                    return new PagedResult<InvoiceViewModel>(
                        Array.Empty<InvoiceViewModel>(),
                        0,
                        1,
                        filter.NormalizedPageSize);
                }

                filter.UserId = userId;
                filter.SellerSearch = null;
            }

            var paged = await _invoiceRepository.GetPagedAsync(filter);
            var mapped = paged.Items.Select(i => i.ToViewModel()).ToList();
            return new PagedResult<InvoiceViewModel>(
                mapped,
                paged.TotalCount,
                paged.PageNumber,
                paged.PageSize);
        }

        public async Task<InvoiceViewModel?> GetByIdAsync(int id)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(id);
            if (invoice == null)
                return null;

            if (!_currentUserService.IsAdmin && invoice.UserId != _currentUserService.UserId)
                return null;

            return invoice.ToViewModel();
        }

        public async Task<ServiceResultViewModel> CreateAsync(InvoiceViewModel model)
        {
            var userId = _currentUserService.UserId;
            if (string.IsNullOrWhiteSpace(userId))
                return ServiceResultViewModel.Fail("Usuário não autenticado.");

            var selectedItems = model.InvoiceProducts?
                .Where(p => p.IsSelected && p.Quantity > 0 && p.ProductId > 0)
                .ToList() ?? new List<InvoiceProductViewModel>();

            if (!selectedItems.Any())
                return ServiceResultViewModel.Fail("Selecione pelo menos um produto com quantidade válida.");

            var productIds = selectedItems.Select(p => p.ProductId).Distinct().ToList();
            var dbProducts = (await _productRepository.GetByIdsAsync(productIds))
                .ToDictionary(p => p.Id);

            if (dbProducts.Count != productIds.Count)
                return ServiceResultViewModel.Fail("Um ou mais produtos selecionados são inválidos.");

            var invoiceProducts = selectedItems
                .GroupBy(p => p.ProductId)
                .Select(group =>
                {
                    var dbProduct = dbProducts[group.Key];
                    return new InvoiceProduct
                    {
                        ProductId = dbProduct.Id,
                        Quantity = group.Sum(item => item.Quantity),
                        Price = dbProduct.Price
                    };
                })
                .ToList();

            var invoice = new Invoice
            {
                UserId = userId,
                SellerEmail = _currentUserService.Email ?? "Desconhecido",
                CreatedAt = DateTime.Now,
                Total = invoiceProducts.Sum(ip => ip.Quantity * ip.Price),
                InvoiceProducts = invoiceProducts
            };

            await _invoiceRepository.AddAsync(invoice);
            return ServiceResultViewModel.Ok();
        }

        public async Task DeleteAsync(int id)
        {
            if (!_currentUserService.IsAdmin)
                throw new UnauthorizedAccessException("Apenas administradores podem excluir vendas.");

            var invoice = await _invoiceRepository.GetByIdAsync(id);
            if (invoice == null)
                return;

            await _invoiceRepository.DeleteAsync(invoice);
        }
    }
}
