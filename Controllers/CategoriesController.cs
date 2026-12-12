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

        [Authorize]
        [HttpPost]
        public IActionResult Create(CreateCategoryRequest request)
        {
            var userId = GetAuthenticatedUserId();

            var category = _categoryService.Create(
                userId,
                request);

            if (category is null)
            {
                return NotFound(new
                {
                    message = "Restaurante no encontrado."
                });
            }

            return Created(
                $"/api/users/{userId}/categories",
                category);
        }

        [Authorize]
        [HttpPut("{id:int}")]
        public IActionResult Update(
            int id,
            UpdateCategoryRequest request)
        {
            var userId = GetAuthenticatedUserId();

            var category = _categoryService.Update(
                id,
                userId,
                request);

            if (category is null)
            {
                return CategoryNotFound();
            }

            return Ok(category);
        }

        [Authorize]
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var userId = GetAuthenticatedUserId();

            var wasDeleted = _categoryService.Delete(
                id,
                userId);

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
