namespace ApiRestaurantes.Models.DTOs.ProductsDTOs.Response
{
    public class ProductResponse
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CategoryId { get; set; }

        public bool Featured { get; set; }
        public List<string> Labels { get; set; } = new();
        public int RecommendedFor { get; set; }

        public int Discount { get; set; }
        public bool HasHappyHour { get; set; }

        public int UserId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string RestaurantName { get; set; } = string.Empty;
    }
}
