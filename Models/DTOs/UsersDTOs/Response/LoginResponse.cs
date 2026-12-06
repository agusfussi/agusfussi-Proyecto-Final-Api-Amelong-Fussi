namespace ApiRestaurantes.Models.DTOs.UsersDTOs.Response
{
    public class LoginResponse
    {
        public string AccessToken { get; set; } = string.Empty;

        public string TokenType { get; set; } = "Bearer";

        public UserResponse User { get; set; } = new();
    }
}