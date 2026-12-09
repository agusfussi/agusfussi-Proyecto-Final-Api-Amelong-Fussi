using System.ComponentModel.DataAnnotations;

namespace ApiRestaurantes.Models.DTOs.ProductsDTOs.Request
{
    public class SetDiscountRequest
    {
        [Range(0, 100)]
        public int Discount { get; set; }
    }
}
