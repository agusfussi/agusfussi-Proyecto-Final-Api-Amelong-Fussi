using System.ComponentModel.DataAnnotations;

namespace ApiRestaurantes.Entities
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(typeof(decimal), "0", "1000000")]
        public decimal Price { get; set; }

        public bool Featured { get; set; }
        public List<string> Labels { get; set; } = new();
        public int RecommendedFor { get; set; } = 1;

        [Range(0, 100)]
        public int Discount { get; set; }

        public bool HasHappyHour { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}