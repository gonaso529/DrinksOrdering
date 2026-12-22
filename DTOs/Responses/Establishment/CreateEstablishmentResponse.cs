namespace DrinksOrdering.DTOs.Responses.Establishment
{
    public class CreateEstablishmentResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}
