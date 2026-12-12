using System.Security.Claims;
using ApiRestaurantes.Models.DTOs.UsersDTOs.Request;
using ApiRestaurantes.Models.DTOs.UsersDTOs.Response;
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
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;
        private readonly ICustomAuthenticationService _authenticationService;

        public UsersController(
            IUserService userService,
            ICategoryService categoryService,
            IProductService productService,
            ICustomAuthenticationService authenticationService)
        {
            _userService = userService;
            _categoryService = categoryService;
            _productService = productService;
            _authenticationService = authenticationService;
        }

        [HttpGet]
        public IActionResult GetAllRestaurants()
        {
            var restaurants = _userService.GetAllRestaurants();

            return Ok(restaurants);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetRestaurantById(int id)
        {
            var restaurant = _userService.GetRestaurantById(id);

            if (restaurant is null)
            {
                return NotFound(new
                {
                    message = "Restaurante no encontrado."
                });
            }

            return Ok(restaurant);
        }

        [HttpPost("{id:int}/visits")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult RegisterVisit(int id)
        {
            if (!_userService.RegisterVisit(id))
            {
                return NotFound(new { message = "Restaurante no encontrado." });
            }

            return NoContent();
        }

        [Authorize]
        [HttpGet("me/visits")]
        public ActionResult<VisitReportResponse> GetMyVisitReport()
        {
            var report = _userService.GetVisitReport(GetAuthenticatedUserId());
            if (report is null)
            {
                return NotFound();
            }

            return Ok(report);
        }

        [HttpGet("{id:int}/categories")]
        public IActionResult GetCategories(int id)
        {
            var categories = _categoryService.GetByUserId(id);

            if (categories is null)
            {
                return NotFound(new
                {
                    message = "Restaurante no encontrado."
                });
            }

            return Ok(categories);
        }

        // Menú del restaurante, con filtros opcionales por query string
        [HttpGet("{id:int}/products")]
        public IActionResult GetProducts(
            int id,
            [FromQuery] int? categoryId,
            [FromQuery] bool? featured,
            [FromQuery] bool? discounted,
            [FromQuery] bool? happyHour)
        {
            var products = _productService.GetByUserId(
                id,
                categoryId,
                featured,
                discounted,
                happyHour);

            if (products is null)
            {
                return NotFound(new
                {
                    message = "Restaurante no encontrado."
                });
            }

            return Ok(products);
        }

        [HttpPost("register")]
        public IActionResult Register(
            RegisterUserRequest request)
        {
            var user = _userService.Register(request);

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
        public IActionResult GetMyAccount()
        {
            var userId = GetAuthenticatedUserId();

            var user = _userService.GetById(userId);

            if (user is null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        [Authorize]
        [HttpPut("me")]
        public IActionResult UpdateMyAccount(
            UpdateUserRequest request)
        {
            var userId = GetAuthenticatedUserId();

            var isNameTaken =
                _userService.IsRestaurantNameTaken(
                    request.RestaurantName,
                    userId);

            if (isNameTaken)
            {
                return Conflict(new
                {
                    message = "Ya existe un restaurante con ese nombre."
                });
            }

            var user = _userService.Update(
                userId,
                request);

            if (user is null)
            {
                return NotFound();
            }

            return Ok(user);
        }

        [Authorize]
        [HttpDelete("me")]
        public IActionResult DeleteMyAccount()
        {
            var userId = GetAuthenticatedUserId();

            var wasDeleted =
                _userService.Delete(userId);

            if (!wasDeleted)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            var result = _authenticationService.Login(request);

            if (result is null)
            {
                return Unauthorized(new
                {
                    message = "Nombre del restaurante o contraseña incorrectos."
                });
            }

            return Ok(result);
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
