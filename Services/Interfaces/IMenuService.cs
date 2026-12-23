using DrinksOrdering.DTOs.Responses;

namespace DrinksOrdering.Services.Interfaces
{
    public interface IMenuService
    {
        Task<List<CategoryResponse>?> GetMenuAsync(int establishmentId, CancellationToken ct);
    }
}
