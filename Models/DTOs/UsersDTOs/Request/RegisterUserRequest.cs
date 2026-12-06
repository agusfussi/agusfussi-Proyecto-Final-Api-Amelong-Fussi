using System.ComponentModel.DataAnnotations;

namespace ApiRestaurantes.Models.DTOs.UsersDTOs.Request
{
    public class RegisterUserRequest
    {
        [Required]
        [MaxLength(120)]
        public string RestaurantName { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(254)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;
    }
}
