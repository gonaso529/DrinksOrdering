using DrinksOrdering.Data;
using DrinksOrdering.DTOs.Responses.Product;
using DrinksOrdering.DTOs.Responses;
using DrinksOrdering.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DrinksOrdering.Services
{
    public class MenuService(AppDbContext db) : IMenuService
    {
        public async Task<List<CategoryResponse>?> GetMenuAsync(
        int establishmentId,
        CancellationToken ct)
        {
            // Verificar que el establecimiento exista y esté activo.
            var establishmentExists = await db.Establishments
                .AsNoTracking()
                .AnyAsync(
                    e => e.Id == establishmentId && e.IsActive,
                    ct);

            if (!establishmentExists)
                return null;

            // Obtener categorías y productos disponibles.
            var entities = await db.Categories
                .AsNoTracking()
                .Where(c => c.EstablishmentId == establishmentId && c.IsVisible)
                .OrderBy(c => c.SortOrder)
                .ThenBy(c => c.Name)
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    Name = c.Name,
                    SortOrder = c.SortOrder,
                    IsVisible = c.IsVisible,

                    Products = c.Products
                        .Where(p =>
                            p.EstablishmentId == establishmentId)
                        .OrderBy(p => p.Name)
                        .Select(p => new ProductResponse
                        {
                            Id = p.Id,
                            CategoryId = p.CategoryId,
                            Name = p.Name,
                            Description = p.Description,
                            ImageUrl = p.ImageUrl,
                            Price = p.Price,
                            IsAvailable = p.IsAvailable
                        })
                        .ToList()
                })
                .ToListAsync(ct);

            return entities;
        }
    }
}
