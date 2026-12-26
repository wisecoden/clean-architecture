using CleanArch.Application.Interfaces;
using CleanArch.Application.Mappings;
using CleanArch.Application.ViewModels;
using CleanArch.Domain.Interfaces;

namespace CleanArch.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly ICurrentUserService _currentUserService;

        public CategoryService(
            ICategoryRepository categoryRepository,
            ICurrentUserService currentUserService)
        {
            _categoryRepository = categoryRepository;
            _currentUserService = currentUserService;
        }

        public async Task<IEnumerable<CategoryViewModel>> GetAllAsync()
        {
            var rows = await _categoryRepository.GetAllWithProductCountAsync();
            return rows.Select(r => r.Category.ToViewModel(r.ProductCount)).ToList();
        }

        public async Task<CategoryViewModel?> GetByIdAsync(int? id)
        {
            var entity = await _categoryRepository.GetByIdAsync(id);
            return entity?.ToViewModel();
        }

        public async Task<ServiceResultViewModel> AddAsync(CategoryViewModel model)
        {
            if (!_currentUserService.IsAdmin)
                return ServiceResultViewModel.Fail("Apenas administradores podem criar categorias.");

            var name = model.Name.Trim();
            if (await _categoryRepository.ExistsByNameAsync(name))
                return ServiceResultViewModel.Fail("Já existe uma categoria cadastrada com este nome.");

            await _categoryRepository.AddAsync(model.ToEntity());
            return ServiceResultViewModel.Ok();
        }

        public async Task<ServiceResultViewModel> UpdateAsync(CategoryViewModel model)
        {
            if (!_currentUserService.IsAdmin)
                return ServiceResultViewModel.Fail("Apenas administradores podem editar categorias.");

            var existing = await _categoryRepository.GetByIdAsync(model.Id);
            if (existing == null)
                return ServiceResultViewModel.Fail("Categoria não encontrada.");

            var name = model.Name.Trim();
            if (await _categoryRepository.ExistsByNameAsync(name, model.Id))
                return ServiceResultViewModel.Fail("Já existe outra categoria cadastrada com este nome.");

            existing.Name = name;
            await _categoryRepository.UpdateAsync(existing);
            return ServiceResultViewModel.Ok();
        }

        public async Task<ServiceResultViewModel> RemoveAsync(int? id)
        {
            if (!_currentUserService.IsAdmin)
                return ServiceResultViewModel.Fail("Apenas administradores podem excluir categorias.");

            var existing = await _categoryRepository.GetByIdAsync(id);
            if (existing == null)
                return ServiceResultViewModel.Fail("Categoria não encontrada.");

            if (await _categoryRepository.HasProductsAsync(existing.Id))
                return ServiceResultViewModel.Fail("Não é possível excluir esta categoria pois existem produtos vinculados a ela.");

            await _categoryRepository.RemoveAsync(existing);
            return ServiceResultViewModel.Ok();
        }
    }
}
