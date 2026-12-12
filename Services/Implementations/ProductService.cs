using ApiRestaurantes.Entities;
using ApiRestaurantes.Models.DTOs.ProductsDTOs.Request;
using ApiRestaurantes.Models.DTOs.ProductsDTOs.Response;
using ApiRestaurantes.Repositories.Interfaces;
using ApiRestaurantes.Services.Interfaces;

namespace ApiRestaurantes.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryService _categoryService;
        private readonly IUserService _userService;

        public ProductService(
            IProductRepository productRepository,
            ICategoryService categoryService,
            IUserService userService)
        {
            _productRepository = productRepository;
            _categoryService = categoryService;
            _userService = userService;
        }

        // Devuelve null si el restaurante no existe
        public async Task<List<ProductResponse>?> GetByUserIdAsync(
            int userId,
            int? categoryId = null,
            bool? featured = null,
            bool? discounted = null,
            bool? happyHour = null)
        {
            var restaurant = await _userService.GetRestaurantByIdAsync(userId);

            if (restaurant is null)
            {
                return null;
            }

            var products = await _productRepository.GetByUserIdAsync(
                userId,
                categoryId,
                featured,
                discounted,
                happyHour);

            return products.Select(ToResponse).ToList();
        }

        public async Task<ProductResponse?> GetByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            return product is null ? null : ToResponse(product);
        }

        public async Task<bool> IsOwnerAsync(int id, int userId)
        {
            return await GetOwnProductAsync(id, userId) is not null;
        }

        // Devuelve null si la categoría no existe o es de otro restaurante
        public async Task<ProductResponse?> CreateAsync(
            int userId,
            CreateProductRequest request)
        {
            if (!await _categoryService.BelongsToUserAsync(
                    request.CategoryId,
                    userId))
            {
                return null;
            }

            var product = new Product
            {
                Name = request.Name.Trim(),
                Description = request.Description.Trim(),
                Price = request.Price,
                CategoryId = request.CategoryId,
                Featured = request.Featured,
                Labels = request.Labels,
                RecommendedFor = request.RecommendedFor,
                Discount = request.Discount,
                HasHappyHour = request.HasHappyHour,
                UserId = userId
            };

            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();

            // Se vuelve a leer para traer los nombres de categoría y restaurante
            return await GetByIdAsync(product.Id);
        }

        // Devuelve null si el producto o la categoría no son del restaurante
        public async Task<ProductResponse?> UpdateAsync(
            int id,
            int userId,
            UpdateProductRequest request)
        {
            var product = await GetOwnProductAsync(id, userId);

            if (product is null ||
                !await _categoryService.BelongsToUserAsync(
                    request.CategoryId,
                    userId))
            {
                return null;
            }

            product.Name = request.Name.Trim();
            product.Description = request.Description.Trim();
            product.Price = request.Price;
            product.CategoryId = request.CategoryId;
            product.Featured = request.Featured;
            product.Labels = request.Labels;
            product.RecommendedFor = request.RecommendedFor;
            product.Discount = request.Discount;
            product.HasHappyHour = request.HasHappyHour;

            await _productRepository.SaveChangesAsync();

            return await GetByIdAsync(product.Id);
        }

        public async Task<bool> DeleteAsync(int id, int userId)
        {
            var product = await GetOwnProductAsync(id, userId);

            if (product is null)
            {
                return false;
            }

            _productRepository.Delete(product);
            await _productRepository.SaveChangesAsync();

            return true;
        }

        public async Task<ProductResponse?> SetDiscountAsync(
            int id,
            int userId,
            SetDiscountRequest request)
        {
            var product = await GetOwnProductAsync(id, userId);

            if (product is null)
            {
                return null;
            }

            product.Discount = request.Discount;

            await _productRepository.SaveChangesAsync();

            return ToResponse(product);
        }

        // Si el happy hour está prendido lo apaga, y al revés
        public async Task<ProductResponse?> ToggleHappyHourAsync(
            int id,
            int userId)
        {
            var product = await GetOwnProductAsync(id, userId);

            if (product is null)
            {
                return null;
            }

            product.HasHappyHour = !product.HasHappyHour;

            await _productRepository.SaveChangesAsync();

            return ToResponse(product);
        }

        // Devuelve null si el producto no existe o es de otro restaurante
        private async Task<Product?> GetOwnProductAsync(int id, int userId)
        {
            var product = await _productRepository.GetByIdAsync(id);

            return product?.UserId == userId ? product : null;
        }

        private static ProductResponse ToResponse(Product product)
        {
            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                CategoryId = product.CategoryId,
                Featured = product.Featured,
                Labels = product.Labels,
                RecommendedFor = product.RecommendedFor,
                Discount = product.Discount,
                HasHappyHour = product.HasHappyHour,
                UserId = product.UserId,
                CategoryName = product.Category.Name,
                RestaurantName = product.User.RestaurantName
            };
        }
    }
}
