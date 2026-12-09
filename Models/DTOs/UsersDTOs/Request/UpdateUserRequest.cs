using System.ComponentModel.DataAnnotations;

namespace ApiRestaurantes.Models.DTOs.UsersDTOs.Request
{
    public class UpdateUserRequest
    {
        [Required]
        [MaxLength(120)]
        public string RestaurantName { get; set; } = string.Empty;

        [Required]
        [MaxLength(80)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(80)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [MaxLength(30)]
        public string PhoneNumber { get; set; } = string.Empty;

        // Opcional: si viene vacía se mantiene la contraseña actual
        public string? Password { get; set; }
    }
}
