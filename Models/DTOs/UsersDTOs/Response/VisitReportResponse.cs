namespace ApiRestaurantes.Models.DTOs.UsersDTOs.Response
{
    public class VisitReportResponse
    {
        public int RestaurantId { get; set; }
        public string RestaurantName { get; set; } = string.Empty;
        public int VisitCount { get; set; }
    }
}
