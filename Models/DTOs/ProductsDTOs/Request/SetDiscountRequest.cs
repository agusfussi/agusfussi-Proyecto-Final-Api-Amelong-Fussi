using System.ComponentModel.DataAnnotations;

namespace ApiRestaurantes.Models.DTOs.ProductsDTOs.Request
{
    public class SetDiscountRequest
    {
        [Range(typeof(decimal), "0", "100")]
        public decimal DiscountPercentage { get; set; }
    }
}
