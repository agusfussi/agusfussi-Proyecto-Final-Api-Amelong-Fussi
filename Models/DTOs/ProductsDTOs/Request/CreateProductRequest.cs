using System.ComponentModel.DataAnnotations;

namespace ApiRestaurantes.Models.DTOs.ProductsDTOs.Request
{
    public class CreateProductRequest
    {
        [Required]
        [MaxLength(120)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "1000000")]
        public decimal Price { get; set; }

        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }

        public bool Featured { get; set; }

        public List<string> Labels { get; set; } = new();

        [Range(1, 100)]
        public int RecommendedFor { get; set; } = 1;

        [Range(0, 100)]
        public int Discount { get; set; }

        public bool HasHappyHour { get; set; }
    }
}
