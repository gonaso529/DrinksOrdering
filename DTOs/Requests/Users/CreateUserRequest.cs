namespace DrinksOrdering.DTOs.Requests.Users
{
    public class CreateUserRequest
    {
        public int EstablishmentId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
