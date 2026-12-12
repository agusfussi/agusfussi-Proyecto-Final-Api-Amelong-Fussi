using ApiRestaurantes.Entities;
using ApiRestaurantes.Models.DTOs.UsersDTOs.Request;
using ApiRestaurantes.Models.DTOs.UsersDTOs.Response;

namespace ApiRestaurantes.Services.Interfaces
{
	public interface IUserService
	{
        List<RestaurantResponse> GetAllRestaurants();

        RestaurantResponse? GetRestaurantById(int id);

        bool RegisterVisit(int restaurantId);

        VisitReportResponse? GetVisitReport(int restaurantId);

        UserResponse? GetById(int id);

		UserResponse? Register(RegisterUserRequest request);

		UserResponse? Update(
			int id,
			UpdateUserRequest request);

		bool IsRestaurantNameTaken(
			string restaurantName,
			int userId);

		User? Authenticate(
			string restaurantName,
			string password);

		bool Delete(int id);
	}
}
