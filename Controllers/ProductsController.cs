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

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var product = _productService.GetById(id);

            if (product is null)
            {
                return ProductNotFound();
            }

            return Ok(product);
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult GetMyProducts()
        {
            var userId = GetAuthenticatedUserId();

            var products = _productService.GetByUserId(
                userId);

            if (products is null)
            {
                return RestaurantNotFound();
            }

            return Ok(products);
        }

        [Authorize]
        [HttpPost]
        public IActionResult Create(CreateProductRequest request)
        {
            var userId = GetAuthenticatedUserId();

            var product = _productService.Create(
                userId,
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
        public IActionResult Update(
            int id,
            UpdateProductRequest request)
        {
            var userId = GetAuthenticatedUserId();

            if (!_productService.IsOwner(id, userId))
            {
                return ProductNotFound();
            }

            var product = _productService.Update(
                id,
                userId,
                request);

            if (product is null)
            {
                return InvalidCategory();
            }

            return Ok(product);
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var userId = GetAuthenticatedUserId();

            var wasDeleted = _productService.Delete(
                id,
                userId);

            if (!wasDeleted)
            {
                return ProductNotFound();
            }

            return NoContent();
        }

        [Authorize]
        [HttpPost("{id:int}/discount")]
        public IActionResult SetDiscount(
            int id,
            SetDiscountRequest request)
        {
            var userId = GetAuthenticatedUserId();

            var product = _productService.SetDiscount(
                id,
                userId,
                request);

            if (product is null)
            {
                return ProductNotFound();
            }

            return Ok(product);
        }

        [Authorize]
        [HttpPut("{id:int}/happyHour")]
        public IActionResult ToggleHappyHour(int id)
        {
            var userId = GetAuthenticatedUserId();

            var product = _productService.ToggleHappyHour(
                id,
                userId);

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

        // El id viaja en el claim "sub", que .NET lee como NameIdentifier
        private int GetAuthenticatedUserId()
        {
            return int.Parse(User.Claims
                .FirstOrDefault(claim =>
                    claim.Type == ClaimTypes.NameIdentifier)!
                .Value);
        }
    }
}
