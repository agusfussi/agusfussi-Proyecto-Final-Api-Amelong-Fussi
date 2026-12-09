using System.ComponentModel.DataAnnotations;

namespace ApiRestaurantes.Models.DTOs.UsersDTOs.Request
{
    public class LoginRequest
    {
        [Required]
        [MaxLength(120)]
        public string RestaurantName { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;
    }
}
