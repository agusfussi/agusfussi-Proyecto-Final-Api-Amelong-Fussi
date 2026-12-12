using ApiRestaurantes.Models.DTOs.UsersDTOs.Request;
using ApiRestaurantes.Models.DTOs.UsersDTOs.Response;

namespace ApiRestaurantes.Services.Interfaces
{
	public interface IUserService
	{
        Task<List<RestaurantResponse>> GetAllRestaurantsAsync();

        Task<RestaurantResponse?> GetRestaurantByIdAsync(int id);

        Task<UserResponse?> GetByIdAsync(int id);

		Task<UserResponse?> RegisterAsync(RegisterUserRequest request);

		Task<UserResponse?> UpdateAsync(
			int id,
			UpdateUserRequest request);

		Task<bool> IsRestaurantNameTakenAsync(
			string restaurantName,
			int userId);

		Task<bool> DeleteAsync(int id);
	}
}