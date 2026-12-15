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
        
        public List<CategoryResponse>? GetByUserId(int userId)
        {
            var restaurant = _userService.GetRestaurantById(userId);

            if (restaurant is null)
            {
                return null;
            }

            var categories = _categoryRepository.GetByUserId(userId);

            return categories.Select(ToResponse).ToList();
        }

        public bool BelongsToUser(int id, int userId)
        {
            return GetOwnCategory(id, userId) is not null;
        }
        
        public CategoryResponse? Create(
            int userId,
            CreateCategoryRequest request)
        {
            var restaurant = _userService.GetRestaurantById(userId);

            if (restaurant is null)
            {
                return null;
            }

            var category = new Category
            {
                Name = request.Name.Trim(),
                UserId = userId
            };

            _categoryRepository.Add(category);

            return ToResponse(category);
        }

        public CategoryResponse? Update(
            int id,
            int userId,
            UpdateCategoryRequest request)
        {
            var category = GetOwnCategory(id, userId);

            if (category is null)
            {
                return null;
            }

            category.Name = request.Name.Trim();

            _categoryRepository.Update(category);

            return ToResponse(category);
        }
        
        public bool Delete(int id, int userId)
        {
            if (!BelongsToUser(id, userId))
            {
                return false;
            }

            return _categoryRepository.Delete(id);
        }
        
        private Category? GetOwnCategory(int id, int userId)
        {
            var category = _categoryRepository.GetById(id);

            if (category is null || category.UserId != userId)
            {
                return null;
            }

            return category;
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
