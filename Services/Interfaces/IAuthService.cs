using DrinksOrdering.DTOs.Requests.Auth;
using DrinksOrdering.DTOs.Responses.Auth;

namespace DrinksOrdering.Services.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct);
    }
}
