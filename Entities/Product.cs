namespace ApiRestaurantes.Entities
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "1000000")]
        public decimal Price { get; set; }

        [Range(typeof(decimal), "0", "100")]
        public decimal DiscountPercentage { get; set; }

        public bool IsHappyHour { get; set; }
        public bool IsFeatured { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}