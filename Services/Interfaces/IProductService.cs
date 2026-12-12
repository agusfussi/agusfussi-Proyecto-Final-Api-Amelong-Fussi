using ApiRestaurantes.Models.DTOs.ProductsDTOs.Request;
using ApiRestaurantes.Models.DTOs.ProductsDTOs.Response;

namespace ApiRestaurantes.Services.Interfaces
{
    public interface IProductService
    {
        List<ProductResponse>? GetByUserId(
            int userId,
            int? categoryId = null,
            bool? featured = null,
            bool? discounted = null,
            bool? happyHour = null);

        ProductResponse? GetById(int id);

        bool IsOwner(int id, int userId);

        ProductResponse? Create(
            int userId,
            CreateProductRequest request);

        ProductResponse? Update(
            int id,
            int userId,
            UpdateProductRequest request);

        bool Delete(int id, int userId);

        ProductResponse? SetDiscount(
            int id,
            int userId,
            SetDiscountRequest request);

        ProductResponse? ToggleHappyHour(int id, int userId);
    }
}
