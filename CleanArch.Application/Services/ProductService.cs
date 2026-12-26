using CleanArch.Application.Interfaces;
using CleanArch.Application.Mappings;
using CleanArch.Application.ViewModels;
using CleanArch.Domain.Interfaces;
using CleanArch.Domain.Pagination;
using CleanArch.Domain.Validation;

namespace CleanArch.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICurrentUserService _currentUserService;

        public ProductService(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            ICurrentUserService currentUserService)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _currentUserService = currentUserService;
        }

        public async Task<IEnumerable<ProductViewModel>> GetProductsAsync()
        {
            var products = await _productRepository.GetProductsAsync();
            return products.Select(p => p.ToViewModel()).ToList();
        }

        public async Task<PagedResult<ProductViewModel>> GetPagedAsync(ProductFilter filter)
        {
            var paged = await _productRepository.GetPagedAsync(filter);
            var mappedItems = paged.Items.Select(p => p.ToViewModel()).ToList();
            return new PagedResult<ProductViewModel>(
                mappedItems,
                paged.TotalCount,
                paged.PageNumber,
                paged.PageSize);
        }

        public async Task<ProductViewModel?> GetByIdAsync(int? id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            return product?.ToViewModel();
        }

        public async Task<ServiceResultViewModel> AddAsync(ProductViewModel model)
        {
            if (!_currentUserService.IsAdmin)
                return ServiceResultViewModel.Fail("Apenas administradores podem cadastrar produtos.");

            try
            {
                var allowedCategoryIds = await FilterAllowedCategoryIdsAsync(model.CategoryIds);
                var product = model.ToEntity(allowedCategoryIds);

                await _productRepository.AddAsync(product);
                return ServiceResultViewModel.Ok();
            }
            catch (DomainExceptionValidation ex)
            {
                return ServiceResultViewModel.Fail(ex.Message);
            }
        }

        public async Task<ServiceResultViewModel> UpdateAsync(ProductViewModel model)
        {
            if (!_currentUserService.IsAdmin)
                return ServiceResultViewModel.Fail("Apenas administradores podem editar produtos.");

            var existing = await _productRepository.GetByIdAsync(model.Id);
            if (existing == null)
                return ServiceResultViewModel.Fail("Produto não encontrado.");

            try
            {
                existing.Update(model.Name, model.Description, model.Price);

                var allowedCategoryIds = await FilterAllowedCategoryIdsAsync(model.CategoryIds);
                existing.SetCategories(allowedCategoryIds);

                await _productRepository.UpdateAsync(existing);
                return ServiceResultViewModel.Ok();
            }
            catch (DomainExceptionValidation ex)
            {
                return ServiceResultViewModel.Fail(ex.Message);
            }
        }

        public async Task<ServiceResultViewModel> RemoveAsync(int? id)
        {
            if (!_currentUserService.IsAdmin)
                return ServiceResultViewModel.Fail("Apenas administradores podem excluir produtos.");

            var product = await _productRepository.GetByIdAsync(id);
            if (product == null)
                return ServiceResultViewModel.Fail("Produto não encontrado.");

            if (await _productRepository.HasSalesAsync(product.Id))
                return ServiceResultViewModel.Fail("Não é possível excluir este produto pois ele já está vinculado a vendas registradas.");

            await _productRepository.RemoveAsync(product);
            return ServiceResultViewModel.Ok();
        }

        private async Task<List<int>> FilterAllowedCategoryIdsAsync(IEnumerable<int>? requestedIds)
        {
            if (requestedIds == null)
                return new List<int>();

            var distinctRequested = requestedIds.Distinct().ToList();
            if (distinctRequested.Count == 0)
                return new List<int>();

            var allowedCategories = await _categoryRepository.GetAllAsync();
            var allowedSet = allowedCategories.Select(c => c.Id).ToHashSet();

            return distinctRequested.Where(id => allowedSet.Contains(id)).ToList();
        }
    }
}
