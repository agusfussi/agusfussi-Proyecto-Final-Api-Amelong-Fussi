using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ApiRestaurantes.Models.DTOs.UsersDTOs.Request;
using ApiRestaurantes.Models.DTOs.UsersDTOs.Response;
using ApiRestaurantes.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;

namespace ApiRestaurantes.Services.Implementations
{
    public class CustomAuthenticationService
        : ICustomAuthenticationService
    {
        private readonly IUserService _userService;
        private readonly IConfiguration _configuration;

        public CustomAuthenticationService(
            IUserService userService,
            IConfiguration configuration)
        {
            _userService = userService;
            _configuration = configuration;
        }

        public LoginResponse? Login(LoginRequest request)
        {
            var user = _userService.Authenticate(
                request.RestaurantName,
                request.Password);

            if (user is null)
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