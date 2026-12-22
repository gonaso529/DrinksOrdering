using DrinksOrdering.Data;
using DrinksOrdering.DTOs.Requests.Establishment;
using DrinksOrdering.DTOs.Responses.Establishment;
using DrinksOrdering.Models;
using DrinksOrdering.Services.Interfaces;

namespace DrinksOrdering.Services
{
    public class EstablishmentService: IEstablishmentService
    {
        private readonly AppDbContext db;

        public EstablishmentService(AppDbContext db)
        {
            this.db = db;
        }

        public async Task<CreateEstablishmentResponse> CreateEstablishmentAsync(
            CreateEstablishmentRequest request,
            CancellationToken ct)
        {
            var name = request.Name.Trim();

            var establishment = new Establishment
            {
                Name = name,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            db.Establishments.Add(establishment);

            await db.SaveChangesAsync(ct);

            return new CreateEstablishmentResponse
            {
                Id = establishment.Id,
                Name = establishment.Name,
                IsActive = establishment.IsActive,
                CreatedAtUtc = establishment.CreatedAtUtc
            };
        }
    }
}
