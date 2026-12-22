using DrinksOrdering.Data;
using DrinksOrdering.DTOs.Requests.Auth;
using DrinksOrdering.DTOs.Responses.Auth;
using DrinksOrdering.Models;
using DrinksOrdering.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DrinksOrdering.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext db;
    private readonly IConfiguration configuration;
    private readonly IPasswordHasher<User> passwordHasher;

    public AuthService(
        AppDbContext db,
        IConfiguration configuration,
        IPasswordHasher<User> passwordHasher)
    {
        this.db = db;
        this.configuration = configuration;
        this.passwordHasher = passwordHasher;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct)
    {
        var normalizedUsername = request.Username.Trim().ToUpperInvariant();

        var user = await db.Users
            .Include(x => x.Establishment)
            .SingleOrDefaultAsync(
                x => x.EstablishmentId == request.EstablishmentId &&
                     x.NormalizedUsername == normalizedUsername,
                ct);

        if (user == null ||
            !user.IsActive ||
            user.Establishment == null ||
            !user.Establishment.IsActive)
        {
            return null;
        }

        var passwordResult = passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.Password);

        if (passwordResult == PasswordVerificationResult.Failed)
        {
            return null;
        }

        // Actualizar hash si el algoritmo necesita mejorar.
        if (passwordResult == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(
                user,
                request.Password);

            await db.SaveChangesAsync(ct);
        }

        var jwtKey = configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "Jwt:Key no está configurada.");

        var issuer = configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException(
                "Jwt:Issuer no está configurado.");

        var audience = configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException(
                "Jwt:Audience no está configurado.");

        var expirationMinutes = configuration.GetValue<int>(
            "Jwt:ExpirationInMinutes");

        if (expirationMinutes <= 0)
            throw new InvalidOperationException(
                "Jwt:ExpirationInMinutes debe ser mayor a cero.");

        var key = new SymmetricSecurityKey(
            Convert.FromBase64String(jwtKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var expiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),

            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),

            new(ClaimTypes.Name, user.Username),

            new(ClaimTypes.Role, user.Role.ToString()),

            new("establishmentId", user.EstablishmentId.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );

        return new LoginResponse
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            ExpiresAtUtc = expiresAt,
            UserId = user.Id,
            EstablishmentId = user.EstablishmentId,
            Username = user.Username,
            FullName = user.FullName,
            Role = user.Role.ToString()
        };
    }
}
