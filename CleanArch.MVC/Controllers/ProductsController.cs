using CleanArch.Application.Interfaces;
using CleanArch.Application.ViewModels;
using CleanArch.Domain.Constants;
using CleanArch.Domain.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CleanArch.MVC.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ProductsController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm, int? categoryId, int page = 1)
        {
            var filter = new ProductFilter
            {
                SearchTerm = searchTerm,
                CategoryId = categoryId,
                PageNumber = page,
                PageSize = 8
            };

            var pagedProducts = await _productService.GetPagedAsync(filter);
            var categories = (await _categoryService.GetAllAsync()).ToList();

            var viewModel = new ProductIndexViewModel
            {
                Products = pagedProducts,
                SearchTerm = searchTerm?.Trim(),
                CategoryId = categoryId,
                Categories = categories
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var productVM = await _productService.GetByIdAsync(id);
            if (productVM == null)
                return NotFound();

            return View(productVM);
        }

        [HttpGet]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Create()
        {
            await PopulateCategoriesViewBagAsync();
            return View(new ProductViewModel());
        }

        [HttpPost]
        [Authorize(Roles = AppRoles.Admin)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductViewModel product)
        {
            if (ModelState.IsValid)
            {
                var result = await _productService.AddAsync(product);
                if (!result.Success)
                {
                    foreach (var error in result.Errors)
                        ModelState.AddModelError(string.Empty, error);

                    await PopulateCategoriesViewBagAsync(product.CategoryIds);
                    return View(product);
                }

                return RedirectToAction(nameof(Index));
            }

            await PopulateCategoriesViewBagAsync(product.CategoryIds);
            return View(product);
        }

        [HttpGet]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var productVM = await _productService.GetByIdAsync(id);
            if (productVM == null)
                return NotFound();

            await PopulateCategoriesViewBagAsync(productVM.CategoryIds);
            return View(productVM);
        }

        [HttpPost]
        [Authorize(Roles = AppRoles.Admin)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ProductViewModel productVM)
        {
            if (ModelState.IsValid)
            {
                var result = await _productService.UpdateAsync(productVM);
                if (!result.Success)
                {
                    foreach (var error in result.Errors)
                        ModelState.AddModelError(string.Empty, error);

                    await PopulateCategoriesViewBagAsync(productVM.CategoryIds);
                    return View(productVM);
                }

                return RedirectToAction(nameof(Index));
            }

            await PopulateCategoriesViewBagAsync(productVM.CategoryIds);
            return View(productVM);
        }

        [HttpGet]
        [Authorize(Roles = AppRoles.Admin)]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var productVM = await _productService.GetByIdAsync(id);
            if (productVM == null)
                return NotFound();

            return View(productVM);
        }

        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = AppRoles.Admin)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _productService.RemoveAsync(id);
            if (!result.Success)
            {
                var productVM = await _productService.GetByIdAsync(id);
                if (productVM == null)
                    return NotFound();

                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error);

                return View("Delete", productVM);
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateCategoriesViewBagAsync(IEnumerable<int>? selectedIds = null)
        {
            var categories = await _categoryService.GetAllAsync();
            ViewBag.Categories = new MultiSelectList(categories, "Id", "Name", selectedIds);
        }
    }
}
