using DrinksOrdering.DTOs.Requests.Users;
using DrinksOrdering.DTOs.Responses.Users;

namespace DrinksOrdering.Services.Interfaces
{
    public interface IUsersService
    {
        Task<CreateUserResponse?> CreateUserAsync(CreateUserRequest request, CancellationToken ct);
    }
}
