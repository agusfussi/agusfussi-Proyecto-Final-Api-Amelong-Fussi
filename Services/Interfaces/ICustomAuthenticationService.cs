using ApiRestaurantes.Models.DTOs.UsersDTOs.Request;
using ApiRestaurantes.Models.DTOs.UsersDTOs.Response;

namespace ApiRestaurantes.Services.Interfaces
{
    public interface ICustomAuthenticationService
    {
        LoginResponse? Login(LoginRequest request);
    }
}