using DrinksOrdering.Data;
using DrinksOrdering.DTOs.Requests.Product;
using DrinksOrdering.DTOs.Responses.Product;
using DrinksOrdering.Models;
using DrinksOrdering.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DrinksOrdering.Services;

public class ProductService(AppDbContext db) : IProductService
{
    private const int MaxBulkProducts = 500;

    public async Task<ProductOperationResult> CreateAsync(
        ProductRequest request,
        int establishmentId,
        CancellationToken ct)
    {
        ValidateRequest(request);

        if (!await IsEstablishmentActiveAsync(establishmentId, ct))
        {
            return new ProductOperationResult
            {
                Status = ProductOperationStatus.EstablishmentInactive
            };
        }

        var categoryExists = await db.Categories.AnyAsync(
            c => c.Id == request.CategoryId &&
                 c.EstablishmentId == establishmentId,
            ct);

        if (!categoryExists)
        {
            return new ProductOperationResult
            {
                Status = ProductOperationStatus.CategoryNotFound
            };
        }

        var entity = new Product
        {
            EstablishmentId = establishmentId,
            CategoryId = request.CategoryId,
            Name = request.Name.Trim(),
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            Price = request.Price,
            IsAvailable = request.IsAvailable
        };

        db.Products.Add(entity);
        await db.SaveChangesAsync(ct);

        return new ProductOperationResult
        {
            Status = ProductOperationStatus.Created,
            Product = MapToResponse(entity)
        };
    }

    public async Task<ProductOperationResult> CreateManyAsync(
        List<ProductRequest> requests,
        int establishmentId,
        CancellationToken ct)
    {
        if (requests.Count == 0 || requests.Count > MaxBulkProducts)
        {
            throw new ArgumentException(
                $"La carga debe tener entre 1 y {MaxBulkProducts} productos.");
        }

        if (!await IsEstablishmentActiveAsync(establishmentId, ct))
        {
            return new ProductOperationResult
            {
                Status = ProductOperationStatus.EstablishmentInactive
            };
        }

        var categoryIds = await db.Categories
            .AsNoTracking()
            .Where(c => c.EstablishmentId == establishmentId)
            .Select(c => c.Id)
            .ToListAsync(ct);

        var errors = new List<string>();
        var entities = new List<Product>();

        for (var i = 0; i < requests.Count; i++)
        {
            var request = requests[i];
            // La fila 1 del Excel son los encabezados.
            var row = i + 2;

            try
            {
                ValidateRequest(request);
            }
            catch (ArgumentException ex)
            {
                errors.Add($"Fila {row}: {ex.Message}");
                continue;
            }

            if (!categoryIds.Contains(request.CategoryId))
                errors.Add($"Fila {row}: categoría inexistente.");
            else if (request.Name.Trim().Length > 150)
                errors.Add($"Fila {row}: el nombre supera los 150 caracteres.");
            else if (request.Description?.Length > 500)
                errors.Add($"Fila {row}: la descripción supera los 500 caracteres.");
            else
                entities.Add(new Product
                {
                    EstablishmentId = establishmentId,
                    CategoryId = request.CategoryId,
                    Name = request.Name.Trim(),
                    Description = request.Description,
                    ImageUrl = request.ImageUrl,
                    Price = request.Price,
                    IsAvailable = request.IsAvailable
                });
        }

        // Si hay un error no se guarda ninguna fila.
        if (errors.Count > 0)
            throw new ArgumentException(string.Join(" ", errors.Take(10)));

        db.Products.AddRange(entities);
        await db.SaveChangesAsync(ct);

        return new ProductOperationResult
        {
            Status = ProductOperationStatus.Created,
            CreatedCount = entities.Count
        };
    }

    public async Task<ProductResponse?> GetByIdAsync(
        int id,
        int establishmentId,
        CancellationToken ct)
    {
        if (!await IsEstablishmentActiveAsync(establishmentId, ct))
            return null;

        var entity = await db.Products
            .AsNoTracking()
            .FirstOrDefaultAsync(
                p => p.Id == id &&
                     p.EstablishmentId == establishmentId,
                ct);

        return entity == null ? null : MapToResponse(entity);
    }

    public async Task<ProductOperationResult> UpdateAsync(
        int id,
        ProductRequest request,
        int establishmentId,
        CancellationToken ct)
    {
        ValidateRequest(request);

        if (!await IsEstablishmentActiveAsync(establishmentId, ct))
        {
            return new ProductOperationResult
            {
                Status = ProductOperationStatus.EstablishmentInactive
            };
        }

        var entity = await db.Products.FirstOrDefaultAsync(
            p => p.Id == id &&
                 p.EstablishmentId == establishmentId,
            ct);

        if (entity == null)
        {
            return new ProductOperationResult
            {
                Status = ProductOperationStatus.NotFound
            };
        }

        var categoryExists = await db.Categories.AnyAsync(
            c => c.Id == request.CategoryId &&
                 c.EstablishmentId == establishmentId,
            ct);

        if (!categoryExists)
        {
            return new ProductOperationResult
            {
                Status = ProductOperationStatus.CategoryNotFound
            };
        }

        entity.CategoryId = request.CategoryId;
        entity.Name = request.Name.Trim();
        entity.Description = request.Description;
        entity.ImageUrl = request.ImageUrl;
        entity.Price = request.Price;
        entity.IsAvailable = request.IsAvailable;

        await db.SaveChangesAsync(ct);

        return new ProductOperationResult
        {
            Status = ProductOperationStatus.Updated,
            Product = MapToResponse(entity)
        };
    }

    public async Task<ProductOperationResult> DeleteAsync(
        int id,
        int establishmentId,
        CancellationToken ct)
    {
        if (!await IsEstablishmentActiveAsync(establishmentId, ct))
        {
            return new ProductOperationResult
            {
                Status = ProductOperationStatus.EstablishmentInactive
            };
        }

        var entity = await db.Products.FirstOrDefaultAsync(
            p => p.Id == id &&
                 p.EstablishmentId == establishmentId,
            ct);

        if (entity == null)
        {
            return new ProductOperationResult
            {
                Status = ProductOperationStatus.NotFound
            };
        }

        db.Products.Remove(entity);
        await db.SaveChangesAsync(ct);

        return new ProductOperationResult
        {
            Status = ProductOperationStatus.Deleted
        };
    }

    public async Task<List<ProductResponse>?> GetAllAsync(
        int establishmentId,
        CancellationToken ct)
    {
        if (!await IsEstablishmentActiveAsync(establishmentId, ct))
            return null;

        var entities = await db.Products
            .AsNoTracking()
            .Where(p =>
                p.EstablishmentId == establishmentId &&
                p.IsAvailable)
            .OrderBy(p => p.Name)
            .ToListAsync(ct);

        return entities.Select(MapToResponse).ToList();
    }

    public async Task<List<ProductResponse>?> GetByCategoryAsync(
        int categoryId,
        int establishmentId,
        CancellationToken ct)
    {
        if (!await IsEstablishmentActiveAsync(establishmentId, ct))
            return null;

        var categoryExists = await db.Categories.AnyAsync(
            c => c.Id == categoryId &&
                 c.EstablishmentId == establishmentId,
            ct);

        if (!categoryExists)
            return null;

        var entities = await db.Products
            .AsNoTracking()
            .Where(p =>
                p.CategoryId == categoryId &&
                p.EstablishmentId == establishmentId &&
                p.IsAvailable)
            .OrderBy(p => p.Name)
            .ToListAsync(ct);

        return entities.Select(MapToResponse).ToList();
    }

    private async Task<bool> IsEstablishmentActiveAsync(
        int establishmentId,
        CancellationToken ct)
    {
        return await db.Establishments
            .AsNoTracking()
            .AnyAsync(
                e => e.Id == establishmentId && e.IsActive,
                ct);
    }

    private static void ValidateRequest(ProductRequest request)
    {
        if (request.Price < 0 || string.IsNullOrWhiteSpace(request.Name))
        {
            throw new ArgumentException(
                "Nombre y precio válido son obligatorios.");
        }

        if (request.CategoryId <= 0)
        {
            throw new ArgumentException(
                "La categoría indicada no es válida.");
        }
    }

    private static ProductResponse MapToResponse(Product entity)
    {
        return new ProductResponse
        {
            Id = entity.Id,
            CategoryId = entity.CategoryId,
            Name = entity.Name,
            Description = entity.Description,
            ImageUrl = entity.ImageUrl,
            Price = entity.Price,
            IsAvailable = entity.IsAvailable
        };
    }
}
