using DrinksOrdering.Data;
using DrinksOrdering.DTOs.Requests.Category;
using DrinksOrdering.DTOs.Responses;
using DrinksOrdering.DTOs.Responses.Product;
using DrinksOrdering.Models;
using DrinksOrdering.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DrinksOrdering.Services;

public class CategoriesService(AppDbContext db) : ICategoriesService
{
    public async Task<CategoryResponse> CreateAsync(
        CategoryRequest request,
        int establishmentId,
        CancellationToken ct)
    {
        ValidateRequest(request);

        var entity = new Category
        {
            EstablishmentId = establishmentId,
            Name = request.Name.Trim(),
            SortOrder = request.SortOrder
        };

        db.Categories.Add(entity);

        await db.SaveChangesAsync(ct);

        return MapToResponse(entity);
    }

    public async Task<CategoryResponse?> GetByIdAsync(
        int establishmentId,
        int categoryId,
        CancellationToken ct)
    {
        var entity = await db.Categories
            .AsNoTracking()
            .Include(c => c.Products.Where(
                p => p.EstablishmentId == establishmentId))
            .FirstOrDefaultAsync(
                c => c.Id == categoryId &&
                     c.EstablishmentId == establishmentId &&
                     c.Establishment.IsActive,
                ct);

        return entity == null
            ? null
            : MapToResponse(entity, includeProducts: true);
    }

    public async Task<List<CategoryResponse>?> GetAllAsync(
        int establishmentId,
        CancellationToken ct)
    {
        var establishmentExists = await db.Establishments
            .AnyAsync(
                e => e.Id == establishmentId && e.IsActive,
                ct);

        if (!establishmentExists)
            return null;

        var entities = await db.Categories
            .AsNoTracking()
            .Where(c => c.EstablishmentId == establishmentId)
            .OrderBy(c => c.SortOrder)
            .ThenBy(c => c.Name)
            .ToListAsync(ct);

        return entities
    .   Select(c => MapToResponse(c))
        .ToList();
    }

    public async Task<CategoryResponse?> UpdateAsync(
        int categoryId,
        int establishmentId,
        CategoryRequest request,
        CancellationToken ct)
    {
        ValidateRequest(request);

        var entity = await db.Categories
            .FirstOrDefaultAsync(
                c => c.Id == categoryId &&
                     c.EstablishmentId == establishmentId,
                ct);

        if (entity == null)
            return null;

        entity.Name = request.Name.Trim();
        entity.SortOrder = request.SortOrder;
        entity.IsVisible = request.IsVisible;

        await db.SaveChangesAsync(ct);

        return MapToResponse(entity);
    }

    public async Task<CategoryDeleteResult> DeleteAsync(
        int categoryId,
        int establishmentId,
        CancellationToken ct)
    {
        var entity = await db.Categories
            .FirstOrDefaultAsync(
                c => c.Id == categoryId &&
                     c.EstablishmentId == establishmentId,
                ct);

        if (entity == null)
            return CategoryDeleteResult.NotFound;

        var hasProducts = await db.Products
            .AnyAsync(
                p => p.CategoryId == categoryId &&
                     p.EstablishmentId == establishmentId,
                ct);

        if (hasProducts)
            return CategoryDeleteResult.HasProducts;

        db.Categories.Remove(entity);

        await db.SaveChangesAsync(ct);

        return CategoryDeleteResult.Deleted;
    }

    private static void ValidateRequest(CategoryRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException(
                "El nombre de la categoría es obligatorio.");
    }

    private static CategoryResponse MapToResponse(
        Category entity,
        bool includeProducts = false)
    {
        var response = new CategoryResponse
        {
            Id = entity.Id,
            Name = entity.Name,
            SortOrder = entity.SortOrder,
            IsVisible = entity.IsVisible
        };

        if (includeProducts)
        {
            response.Products = entity.Products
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
                .ToList();
        }

        return response;
    }
}
