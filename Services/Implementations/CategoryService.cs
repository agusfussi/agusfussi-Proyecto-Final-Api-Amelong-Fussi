using ApiRestaurantes.Entities;
using ApiRestaurantes.Models.DTOs.CategoriesDTOs.Request;
using ApiRestaurantes.Models.DTOs.CategoriesDTOs.Response;
using ApiRestaurantes.Repositories.Interfaces;
using ApiRestaurantes.Services.Interfaces;

namespace ApiRestaurantes.Services.Implementations
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IUserService _userService;

        public CategoryService(
            ICategoryRepository categoryRepository,
            IUserService userService)
        {
            _categoryRepository = categoryRepository;
            _userService = userService;
        }

        // Devuelve null si el restaurante no existe
        public async Task<List<CategoryResponse>?> GetByUserIdAsync(int userId)
        {
            var restaurant = await _userService.GetRestaurantByIdAsync(userId);

            if (restaurant is null)
            {
                return null;
            }

            var categories = await _categoryRepository.GetByUserIdAsync(userId);

            return categories.Select(ToResponse).ToList();
        }

        public async Task<bool> BelongsToUserAsync(int id, int userId)
        {
            return await GetOwnCategoryAsync(id, userId) is not null;
        }

        // Devuelve null si la cuenta del token ya no existe
        public async Task<CategoryResponse?> CreateAsync(
            int userId,
            CreateCategoryRequest request)
        {
            var restaurant = await _userService.GetRestaurantByIdAsync(userId);

            if (restaurant is null)
            {
                return null;
            }

            var category = new Category
            {
                Name = request.Name.Trim(),
                UserId = userId
            };

            await _categoryRepository.AddAsync(category);
            await _categoryRepository.SaveChangesAsync();

            return ToResponse(category);
        }

        public async Task<CategoryResponse?> UpdateAsync(
            int id,
            int userId,
            UpdateCategoryRequest request)
        {
            var category = await GetOwnCategoryAsync(id, userId);

            if (category is null)
            {
                return null;
            }

            category.Name = request.Name.Trim();

            await _categoryRepository.SaveChangesAsync();

            return ToResponse(category);
        }

        // Al borrar la categoría se borran también sus productos (cascada)
        public async Task<bool> DeleteAsync(int id, int userId)
        {
            var category = await GetOwnCategoryAsync(id, userId);

            if (category is null)
            {
                return false;
            }

            _categoryRepository.Delete(category);
            await _categoryRepository.SaveChangesAsync();

            return true;
        }

        // Devuelve null si la categoría no existe o es de otro restaurante
        private async Task<Category?> GetOwnCategoryAsync(int id, int userId)
        {
            var category = await _categoryRepository.GetByIdAsync(id);

            return category?.UserId == userId ? category : null;
        }

        private static CategoryResponse ToResponse(Category category)
        {
            return new CategoryResponse
            {
                Id = category.Id,
                Name = category.Name
            };
        }
    }
}
