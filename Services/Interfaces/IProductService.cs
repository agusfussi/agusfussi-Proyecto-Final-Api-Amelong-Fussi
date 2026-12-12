using ApiRestaurantes.Models.DTOs.ProductsDTOs.Request;
using ApiRestaurantes.Models.DTOs.ProductsDTOs.Response;

namespace ApiRestaurantes.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<ProductResponse>?> GetByUserIdAsync(
            int userId,
            int? categoryId = null,
            bool? featured = null,
            bool? discounted = null,
            bool? happyHour = null);

        Task<ProductResponse?> GetByIdAsync(int id);

        Task<bool> IsOwnerAsync(int id, int userId);

        Task<ProductResponse?> CreateAsync(
            int userId,
            CreateProductRequest request);

        Task<ProductResponse?> UpdateAsync(
            int id,
            int userId,
            UpdateProductRequest request);

        Task<bool> DeleteAsync(int id, int userId);

        Task<ProductResponse?> SetDiscountAsync(
            int id,
            int userId,
            SetDiscountRequest request);

        Task<ProductResponse?> ToggleHappyHourAsync(int id, int userId);
    }
}
