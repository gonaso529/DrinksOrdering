namespace DrinksOrdering.Services.Interfaces
{
    public interface ICurrentTenantService
    {
        int? EstablishmentId { get; }
        string? UserId { get; }
        string? Role { get; }
        bool IsAuthenticated { get; }
    }
}
