using CleanArch.Application.Interfaces;
using CleanArch.Application.ViewModels;
using CleanArch.Domain.Constants;
using CleanArch.Domain.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CleanArch.MVC.Controllers
{
    [Authorize]
    public class InvoiceController : Controller
    {
        private readonly IInvoiceService _invoiceService;
        private readonly IProductService _productService;

        public InvoiceController(IInvoiceService invoiceService, IProductService productService)
        {
            _invoiceService = invoiceService;
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? sellerSearch,
            DateTime? startDate,
            DateTime? endDate,
            int page = 1)
        {
            var filter = new InvoiceFilter
            {
                SellerSearch = sellerSearch,
                StartDate = startDate,
                EndDate = endDate,
                PageNumber = page,
                PageSize = 5
            };

            var pagedInvoices = await _invoiceService.GetPagedAsync(filter);

            var viewModel = new InvoiceIndexViewModel
            {
                Invoices = pagedInvoices,
                SellerSearch = sellerSearch?.Trim(),
                StartDate = startDate,
                EndDate = endDate
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var products = await _productService.GetProductsAsync();
            ViewBag.Products = products.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InvoiceViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Products = (await _productService.GetProductsAsync()).ToList();
                return View(model);
            }

            try
            {
                var result = await _invoiceService.CreateAsync(model);
                if (!result.Success)
                {
                    foreach (var error in result.Errors)
                        ModelState.AddModelError(string.Empty, error);

                    ViewBag.Products = (await _productService.GetProductsAsync()).ToList();
                    return View(model);
                }
            }
            catch (Exception)
            {
                ModelState.AddModelError(string.Empty, "Ocorreu um erro inesperado ao registrar a venda.");
                ViewBag.Products = (await _productService.GetProductsAsync()).ToList();
                return View(model);
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [Authorize(Roles = AppRoles.Admin)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _invoiceService.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
