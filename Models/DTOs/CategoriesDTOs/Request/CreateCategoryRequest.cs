using System.ComponentModel.DataAnnotations;

namespace ApiRestaurantes.Models.DTOs.CategoriesDTOs.Request
{
    public class CreateCategoryRequest
    {
        [Required]
        [MaxLength(80)]
        public string Name { get; set; } = string.Empty;
    }
}
