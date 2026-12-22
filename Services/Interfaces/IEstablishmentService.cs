using DrinksOrdering.DTOs.Requests.Establishment;
using DrinksOrdering.DTOs.Responses.Establishment;

namespace DrinksOrdering.Services.Interfaces
{
    public interface IEstablishmentService
    {
        Task<CreateEstablishmentResponse> CreateEstablishmentAsync(CreateEstablishmentRequest request,CancellationToken ct);
    }
}
