using DrinksOrdering.Data;
using DrinksOrdering.DTOs.Requests.Users;
using DrinksOrdering.DTOs.Responses.Users;
using DrinksOrdering.Enums;
using DrinksOrdering.Models;
using DrinksOrdering.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DrinksOrdering.Services
{
    public class UserService : IUsersService
    {
        private readonly AppDbContext db;
        private readonly IPasswordHasher<User> passwordHasher;

        public UserService(
            AppDbContext db,
            IPasswordHasher<User> passwordHasher)
        {
            this.db = db;
            this.passwordHasher = passwordHasher;
        }

        public async Task<CreateUserResponse?> CreateUserAsync(
            CreateUserRequest request,
            CancellationToken ct)
        {
            var establishment = await db.Establishments
                .SingleOrDefaultAsync(
                    x => x.Id == request.EstablishmentId && x.IsActive,
                    ct);

            if (establishment == null)
                return null;

            // Solo se permite crear el primer usuario
            // de cada establecimiento.
            var hasUsers = await db.Users.AnyAsync(
                x => x.EstablishmentId == request.EstablishmentId,
                ct);

            if (hasUsers)
                return null;

            var username = request.Username.Trim();
            var normalizedUsername = username.ToUpperInvariant();

            var user = new User
            {
                EstablishmentId = establishment.Id,
                Username = username,
                NormalizedUsername = normalizedUsername,
                FullName = request.FullName.Trim(),
                Role = UserRole.Admin,
                IsActive = true,
                CreatedAtUtc = DateTime.UtcNow
            };

            user.PasswordHash = passwordHasher.HashPassword(
                user,
                request.Password);

            db.Users.Add(user);

            await db.SaveChangesAsync(ct);

            return new CreateUserResponse
            {
                Id = user.Id,
                EstablishmentId = user.EstablishmentId,
                Username = user.Username,
                FullName = user.FullName,
                Role = user.Role.ToString()
            };
        }
    }
}

