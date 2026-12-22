namespace DrinksOrdering.DTOs.Responses.Users
{
    public class CreateUserResponse
    {
        public int Id { get; set; }
        public int EstablishmentId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
