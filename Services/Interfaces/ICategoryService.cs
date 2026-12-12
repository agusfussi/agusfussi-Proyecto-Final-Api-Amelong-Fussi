using ApiRestaurantes.Models.DTOs.CategoriesDTOs.Request;
using ApiRestaurantes.Models.DTOs.CategoriesDTOs.Response;

namespace ApiRestaurantes.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryResponse>?> GetByUserIdAsync(int userId);

        Task<bool> BelongsToUserAsync(int id, int userId);

        Task<CategoryResponse?> CreateAsync(
            int userId,
            CreateCategoryRequest request);

        Task<CategoryResponse?> UpdateAsync(
            int id,
            int userId,
            UpdateCategoryRequest request);

        Task<bool> DeleteAsync(int id, int userId);
    }
}
