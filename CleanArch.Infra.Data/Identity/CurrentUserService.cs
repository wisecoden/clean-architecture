using System.Security.Claims;
using CleanArch.Domain.Constants;
using CleanArch.Domain.Interfaces;
using Microsoft.AspNetCore.Http;

namespace CleanArch.Infra.Data.Identity
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? UserId =>
            _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);

        public string? Email =>
            _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Email)
            ?? _httpContextAccessor.HttpContext?.User?.Identity?.Name;

        public bool IsAuthenticated =>
            _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;

        public bool IsAdmin =>
            _httpContextAccessor.HttpContext?.User?.IsInRole(AppRoles.Admin) ?? false;
    }
}
