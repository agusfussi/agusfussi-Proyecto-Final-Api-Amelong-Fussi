using System.Security.Claims;
using ApiRestaurantes.Models.DTOs.ProductsDTOs.Request;
using ApiRestaurantes.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiRestaurantes.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }

        // Público: menú del restaurante, con filtros opcionales por query string
        [HttpGet("/api/users/{userId:int}/products")]
        public async Task<IActionResult> GetByRestaurant(
            int userId,
            [FromQuery] int? categoryId,
            [FromQuery] bool? featured,
            [FromQuery] bool? discounted,
            [FromQuery] bool? happyHour)
        {
            var products = await _productService.GetByUserIdAsync(
                userId,
                categoryId,
                featured,
                discounted,
                happyHour);

            if (products is null)
            {
                return RestaurantNotFound();
            }

            return Ok(products);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product is null)
            {
                return ProductNotFound();
            }

            return Ok(product);
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProducts()
        {
            var userId = GetAuthenticatedUserId();

            if (userId is null)
            {
                return Unauthorized();
            }

            var products = await _productService.GetByUserIdAsync(
                userId.Value);

            if (products is null)
            {
                return RestaurantNotFound();
            }

            return Ok(products);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest request)
        {
            var userId = GetAuthenticatedUserId();

            if (userId is null)
            {
                return Unauthorized();
            }

            var product = await _productService.CreateAsync(
                userId.Value,
                request);

            if (product is null)
            {
                return InvalidCategory();
            }

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.Id },
                product);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateProductRequest request)
        {
            var userId = GetAuthenticatedUserId();

            if (userId is null)
            {
                return Unauthorized();
            }

            if (!await _productService.IsOwnerAsync(id, userId.Value))
            {
                return ProductNotFound();
            }

            var product = await _productService.UpdateAsync(
                id,
                userId.Value,
                request);

            if (product is null)
            {
                return InvalidCategory();
            }

            return Ok(product);
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetAuthenticatedUserId();

            if (userId is null)
            {
                return Unauthorized();
            }

            var wasDeleted = await _productService.DeleteAsync(
                id,
                userId.Value);

            if (!wasDeleted)
            {
                return ProductNotFound();
            }

            return NoContent();
        }

        [Authorize]
        [HttpPost("{id:int}/discount")]
        public async Task<IActionResult> SetDiscount(
            int id,
            SetDiscountRequest request)
        {
            var userId = GetAuthenticatedUserId();

            if (userId is null)
            {
                return Unauthorized();
            }

            var product = await _productService.SetDiscountAsync(
                id,
                userId.Value,
                request);

            if (product is null)
            {
                return ProductNotFound();
            }

            return Ok(product);
        }

        [Authorize]
        [HttpPut("{id:int}/happyHour")]
        public async Task<IActionResult> ToggleHappyHour(int id)
        {
            var userId = GetAuthenticatedUserId();

            if (userId is null)
            {
                return Unauthorized();
            }

            var product = await _productService.ToggleHappyHourAsync(
                id,
                userId.Value);

            if (product is null)
            {
                return ProductNotFound();
            }

            return Ok(product);
        }

        private NotFoundObjectResult RestaurantNotFound()
        {
            return NotFound(new
            {
                message = "Restaurante no encontrado."
            });
        }

        private NotFoundObjectResult ProductNotFound()
        {
            return NotFound(new
            {
                message = "Producto no encontrado."
            });
        }

        private BadRequestObjectResult InvalidCategory()
        {
            return BadRequest(new
            {
                message = "La categoría no existe o no es de tu restaurante."
            });
        }

        private int? GetAuthenticatedUserId()
        {
            var idValue = User
                .FindFirst(ClaimTypes.NameIdentifier)?
                .Value;

            return int.TryParse(idValue, out var id)
                ? id
                : null;
        }
    }
}
