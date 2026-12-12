using System.Security.Claims;
using ApiRestaurantes.Models.DTOs.UsersDTOs.Request;
using ApiRestaurantes.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiRestaurantes.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ICustomAuthenticationService _authenticationService;

        public UsersController(
            IUserService userService,
            ICustomAuthenticationService authenticationService)
        {
            _userService = userService;
            _authenticationService = authenticationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllRestaurants()
        {
            var restaurants = await _userService.GetAllRestaurantsAsync();

            return Ok(restaurants);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetRestaurantById(int id)
        {
            var restaurant = await _userService.GetRestaurantByIdAsync(id);

            if (restaurant is null)
            {
                return NotFound(new
                {
                    message = "Restaurante no encontrado."
                });
            }

            return Ok(restaurant);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterUserRequest request)
        {
            var user = await _userService.RegisterAsync(request);

            if (user is null)
            {
                return Conflict(new
                {
                    message = "Ya existe un restaurante con ese nombre."
                });
            }

            return Created("/api/users/me", user);
        }

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> GetMyAccount()
        {
            var userId = GetAuthenticatedUserId();

            if (userId is null)
            {
                return Unauthorized();
            }

            var user = await _userService.GetByIdAsync(userId.Value);

            if (user is null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        [Authorize]
        [HttpPut("me")]
        public async Task<IActionResult> UpdateMyAccount(
            UpdateUserRequest request)
        {
            var userId = GetAuthenticatedUserId();

            if (userId is null)
            {
                return Unauthorized();
            }

            var isNameTaken =
                await _userService.IsRestaurantNameTakenAsync(
                    request.RestaurantName,
                    userId.Value);

            if (isNameTaken)
            {
                return Conflict(new
                {
                    message = "Ya existe un restaurante con ese nombre."
                });
            }

            var user = await _userService.UpdateAsync(
                userId.Value,
                request);

            if (user is null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        [Authorize]
        [HttpDelete("me")]
        public async Task<IActionResult> DeleteMyAccount()
        {
            var userId = GetAuthenticatedUserId();

            if (userId is null)
            {
                return Unauthorized();
            }

            var wasDeleted =
                await _userService.DeleteAsync(userId.Value);

            if (!wasDeleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var result = await _authenticationService.LoginAsync(request);

            if (result is null)
            {
                return Unauthorized(new
                {
                    message = "Nombre del restaurante o contraseña incorrectos."
                });
            }

            return Ok(result);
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
