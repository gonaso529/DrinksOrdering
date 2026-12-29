using DrinksOrdering.DTOs.Requests.Product;
using DrinksOrdering.DTOs.Responses.Product;

namespace DrinksOrdering.Services.Interfaces
{
    public interface IProductService
    {
        Task<ProductOperationResult> CreateAsync(ProductRequest request, int establishmentId, CancellationToken ct);

        Task<ProductOperationResult> CreateManyAsync(List<ProductRequest> requests, int establishmentId, CancellationToken ct);

        Task<ProductResponse?> GetByIdAsync(int id, int establishmentId, CancellationToken ct);

        Task<ProductOperationResult> UpdateAsync(int id, ProductRequest request, int establishmentId, CancellationToken ct);

        Task<ProductOperationResult> DeleteAsync(int id, int establishmentId, CancellationToken ct);

        Task<List<ProductResponse>?> GetAllAsync(int establishmentId, CancellationToken ct);

        Task<List<ProductResponse>?> GetByCategoryAsync(int categoryId, int establishmentId, CancellationToken ct);
    }

    public enum ProductOperationStatus
    {
        Created,
        Updated,
        Deleted,
        NotFound,
        CategoryNotFound,
        EstablishmentInactive
    }

    public class ProductOperationResult
    {
        public ProductOperationStatus Status { get; set; }

        public ProductResponse? Product { get; set; }

        public int CreatedCount { get; set; }
    }
}

