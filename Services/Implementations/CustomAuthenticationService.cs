using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ApiRestaurantes.Entities;
using ApiRestaurantes.Models.DTOs.UsersDTOs.Request;
using ApiRestaurantes.Models.DTOs.UsersDTOs.Response;
using ApiRestaurantes.Repositories.Interfaces;
using ApiRestaurantes.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace ApiRestaurantes.Services.Implementations
{
    public class CustomAuthenticationService
        : ICustomAuthenticationService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public CustomAuthenticationService(
            IUserRepository userRepository,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        public async Task<LoginResponse?> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByRestaurantNameAsync(
                request.RestaurantName.Trim());

            if (user is null)
            {
                return null;
            }

            var verificationResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                request.Password);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return null;
            }

            var secret = _configuration["Authentication:SecretForKey"]
                ?? throw new InvalidOperationException(
                    "Falta configurar Authentication:SecretForKey.");

            var issuer = _configuration["Authentication:Issuer"]
                ?? throw new InvalidOperationException(
                    "Falta configurar Authentication:Issuer.");

            var audience = _configuration["Authentication:Audience"]
                ?? throw new InvalidOperationException(
                    "Falta configurar Authentication:Audience.");

            var claims = new[]
            {
                // "sub" es el claim del que el front saca el id del usuario
                new Claim(
                    "sub",
                    user.Id.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    user.RestaurantName)
            };

            var signingKey = new SymmetricSecurityKey(
                Encoding.ASCII.GetBytes(secret));

            var credentials = new SigningCredentials(
                signingKey,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: credentials);

            return new LoginResponse
            {
                Token = new JwtSecurityTokenHandler()
                    .WriteToken(token)
            };
        }
    }
}