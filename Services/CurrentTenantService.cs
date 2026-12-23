using DrinksOrdering.Services.Interfaces;
using System.Security.Claims;

namespace DrinksOrdering.Services
{
    public class CurrentTenantService: ICurrentTenantService
    {
        private readonly IHttpContextAccessor httpContextAccessor;

        public CurrentTenantService(
            IHttpContextAccessor httpContextAccessor)
        {
            this.httpContextAccessor = httpContextAccessor;
        }

        private ClaimsPrincipal? User =>
            httpContextAccessor.HttpContext?.User;

        public bool IsAuthenticated =>
            User?.Identity?.IsAuthenticated == true;

        public int? EstablishmentId
        {
            get
            {
                var claim = User?.FindFirst("establishmentId")?.Value;

                return int.TryParse(claim, out var establishmentId)
                    ? establishmentId
                    : null;
            }
        }

        public string? UserId =>
            User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? User?.FindFirst("sub")?.Value;

        public string? Role =>
            User?.FindFirst(ClaimTypes.Role)?.Value;
    }
}
