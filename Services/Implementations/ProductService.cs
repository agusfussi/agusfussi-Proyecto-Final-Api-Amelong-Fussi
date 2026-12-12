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
        public List<ProductResponse>? GetByUserId(
            int userId,
            int? categoryId = null,
            bool? featured = null,
            bool? discounted = null,
            bool? happyHour = null)
        {
            var restaurant = _userService.GetRestaurantById(userId);

            if (restaurant is null)
            {
                return null;
            }

            var products = _productRepository.GetByUserId(
                userId,
                categoryId,
                featured,
                discounted,
                happyHour);

            return products.Select(ToResponse).ToList();
        }

        public ProductResponse? GetById(int id)
        {
            var product = _productRepository.GetById(id);

            return product is null ? null : ToResponse(product);
        }

        public bool IsOwner(int id, int userId)
        {
            return GetOwnProduct(id, userId) is not null;
        }

        // Devuelve null si la categoría no existe o es de otro restaurante
        public ProductResponse? Create(
            int userId,
            CreateProductRequest request)
        {
            if (!_categoryService.BelongsToUser(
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

            _productRepository.Add(product);

            // Se vuelve a leer para traer los nombres de categoría y restaurante
            return GetById(product.Id);
        }

        // Devuelve null si el producto o la categoría no son del restaurante
        public ProductResponse? Update(
            int id,
            int userId,
            UpdateProductRequest request)
        {
            var product = GetOwnProduct(id, userId);

            if (product is null ||
                !_categoryService.BelongsToUser(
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

            _productRepository.Update(product);

            return GetById(product.Id);
        }

        public bool Delete(int id, int userId)
        {
            if (!IsOwner(id, userId))
            {
                return false;
            }

            return _productRepository.Delete(id);
        }

        public ProductResponse? SetDiscount(
            int id,
            int userId,
            SetDiscountRequest request)
        {
            var product = GetOwnProduct(id, userId);

            if (product is null)
            {
                return null;
            }

            product.Discount = request.Discount;

            _productRepository.Update(product);

            return ToResponse(product);
        }

        // Si el happy hour está prendido lo apaga, y al revés
        public ProductResponse? ToggleHappyHour(
            int id,
            int userId)
        {
            var product = GetOwnProduct(id, userId);

            if (product is null)
            {
                return null;
            }

            product.HasHappyHour = !product.HasHappyHour;

            _productRepository.Update(product);

            return ToResponse(product);
        }

        // Devuelve null si el producto no existe o es de otro restaurante
        private Product? GetOwnProduct(int id, int userId)
        {
            var product = _productRepository.GetById(id);

            if (product is null || product.UserId != userId)
            {
                return null;
            }

            return product;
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
