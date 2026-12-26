using CleanArch.Application.Interfaces;
using CleanArch.Application.ViewModels;
using CleanArch.Domain.Constants;
using CleanArch.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Infra.Data.Identity
{
    public class UserManagementService : IUserManagementService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ICurrentUserService _currentUserService;

        public UserManagementService(
            UserManager<ApplicationUser> userManager,
            ICurrentUserService currentUserService)
        {
            _userManager = userManager;
            _currentUserService = currentUserService;
        }

        public async Task<IEnumerable<UserAccountViewModel>> GetUsersAsync()
        {
            var users = await _userManager.Users
                .AsNoTracking()
                .OrderBy(u => u.Email)
                .ToListAsync();

            var result = new List<UserAccountViewModel>(users.Count);
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new UserAccountViewModel
                {
                    Id = user.Id,
                    Email = user.Email ?? user.UserName ?? string.Empty,
                    Role = roles.FirstOrDefault() ?? AppRoles.Seller
                });
            }

            return result;
        }

        public async Task<ServiceResultViewModel> CreateUserAsync(CreateUserViewModel model)
        {
            if (!_currentUserService.IsAdmin)
                return ServiceResultViewModel.Fail("Apenas administradores podem cadastrar colaboradores.");

            var role = model.Role == AppRoles.Admin ? AppRoles.Admin : AppRoles.Seller;
            var email = model.Email.Trim();

            var existing = await _userManager.FindByEmailAsync(email);
            if (existing != null)
                return ServiceResultViewModel.Fail("Já existe um usuário cadastrado com este e-mail.");

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
            {
                return ServiceResultViewModel.Fail(
                    createResult.Errors.Select(e => e.Description).ToArray());
            }

            var roleResult = await _userManager.AddToRoleAsync(user, role);
            if (!roleResult.Succeeded)
            {
                return ServiceResultViewModel.Fail(
                    roleResult.Errors.Select(e => e.Description).ToArray());
            }

            return ServiceResultViewModel.Ok();
        }
    }
}
