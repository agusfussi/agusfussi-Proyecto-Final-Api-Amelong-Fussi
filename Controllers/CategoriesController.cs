using System.Security.Claims;
using ApiRestaurantes.Models.DTOs.CategoriesDTOs.Request;
using ApiRestaurantes.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiRestaurantes.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoriesController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        // Público: la "/" inicial hace que no se use el prefijo api/categories
        [HttpGet("/api/users/{userId:int}/categories")]
        public async Task<IActionResult> GetByRestaurant(int userId)
        {
            var categories = await _categoryService.GetByUserIdAsync(userId);

            if (categories is null)
            {
                return NotFound(new
                {
                    message = "Restaurante no encontrado."
                });
            }

            return Ok(categories);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryRequest request)
        {
            var userId = GetAuthenticatedUserId();

            if (userId is null)
            {
                return Unauthorized();
            }

            var category = await _categoryService.CreateAsync(
                userId.Value,
                request);

            if (category is null)
            {
                return NotFound(new
                {
                    message = "Restaurante no encontrado."
                });
            }

            return Created(
                $"/api/users/{userId.Value}/categories",
                category);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            UpdateCategoryRequest request)
        {
            var userId = GetAuthenticatedUserId();

            if (userId is null)
            {
                return Unauthorized();
            }

            var category = await _categoryService.UpdateAsync(
                id,
                userId.Value,
                request);

            if (category is null)
            {
                return CategoryNotFound();
            }

            return Ok(category);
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

            var wasDeleted = await _categoryService.DeleteAsync(
                id,
                userId.Value);

            if (!wasDeleted)
            {
                return CategoryNotFound();
            }

            return NoContent();
        }

        private NotFoundObjectResult CategoryNotFound()
        {
            return NotFound(new
            {
                message = "Categoría no encontrada."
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
