namespace ApiRestaurantes.Models.DTOs.ProductsDTOs.Response
{
    public class ProductResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CategoryId { get; set; }

        public decimal DiscountPercentage { get; set; }
        public bool IsHappyHour { get; set; }
    }
}
