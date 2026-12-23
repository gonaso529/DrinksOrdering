using DrinksOrdering.DTOs.Requests.Category;
using DrinksOrdering.DTOs.Responses;
using Microsoft.AspNetCore.Mvc;

namespace DrinksOrdering.Services.Interfaces
{
    public interface ICategoriesService
    {
        Task<CategoryResponse> CreateAsync(CategoryRequest request, int establishmentId, CancellationToken ct);
        Task<CategoryResponse?> GetByIdAsync(int establishmentId, int id, CancellationToken ct);
        Task<List<CategoryResponse>?> GetAllAsync(int establishmentId, CancellationToken ct);
        Task<CategoryResponse?> UpdateAsync(int categoryId, int establishmentId, CategoryRequest request, CancellationToken ct);
        Task<CategoryDeleteResult> DeleteAsync(int categoryId, int establishmentId, CancellationToken ct);
    }

    public enum CategoryDeleteResult
    {
        Deleted,
        NotFound,
        HasProducts
    }

}
