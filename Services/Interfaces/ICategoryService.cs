using ApiRestaurantes.Models.DTOs.CategoriesDTOs.Request;
using ApiRestaurantes.Models.DTOs.CategoriesDTOs.Response;

namespace ApiRestaurantes.Services.Interfaces
{
    public interface ICategoryService
    {
        List<CategoryResponse>? GetByUserId(int userId);

        bool BelongsToUser(int id, int userId);

        CategoryResponse? Create(
            int userId,
            CreateCategoryRequest request);

        CategoryResponse? Update(
            int id,
            int userId,
            UpdateCategoryRequest request);

        bool Delete(int id, int userId);
    }
}
