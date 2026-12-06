using System.ComponentModel.DataAnnotations;
namespace ApiRestaurantes.Entities
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(80)]
        public string Name { get; set; } = string.Empty;

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
}
