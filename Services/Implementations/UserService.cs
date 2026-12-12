using ApiRestaurantes.Entities;
using ApiRestaurantes.Models.DTOs.UsersDTOs.Request;
using ApiRestaurantes.Models.DTOs.UsersDTOs.Response;
using ApiRestaurantes.Repositories.Interfaces;
using ApiRestaurantes.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace ApiRestaurantes.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly PasswordHasher<User> _passwordHasher = new();

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<RestaurantResponse>> GetAllRestaurantsAsync()
        {
            var users = await _userRepository.GetAllAsync();

            return users.Select(ToRestaurantResponse).ToList();
        }

        public async Task<RestaurantResponse?> GetRestaurantByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            return user is null ? null : ToRestaurantResponse(user);
        }

        public async Task<UserResponse?> GetByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            return user is null ? null : ToResponse(user);
        }

        public async Task<UserResponse?> RegisterAsync(
            RegisterUserRequest request)
        {
            var restaurantName = request.RestaurantName.Trim();

            var existingUser =
                await _userRepository.GetByRestaurantNameAsync(restaurantName);

            if (existingUser is not null)
            {
                return null;
            }

            var user = new User
            {
                RestaurantName = restaurantName,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Address = request.Address.Trim(),
                PhoneNumber = request.PhoneNumber.Trim()
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(user, request.Password);

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return ToResponse(user);
        }

        public async Task<UserResponse?> UpdateAsync(
            int id,
            UpdateUserRequest request)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user is null)
            {
                return null;
            }

            user.RestaurantName = request.RestaurantName.Trim();
            user.FirstName = request.FirstName.Trim();
            user.LastName = request.LastName.Trim();
            user.Address = request.Address.Trim();
            user.PhoneNumber = request.PhoneNumber.Trim();

            if (!string.IsNullOrWhiteSpace(request.Password))
            {
                user.PasswordHash =
                    _passwordHasher.HashPassword(user, request.Password);
            }

            await _userRepository.SaveChangesAsync();

            return ToResponse(user);
        }

        // Indica si el nombre ya lo usa otro restaurante distinto al del usuario
        public async Task<bool> IsRestaurantNameTakenAsync(
            string restaurantName,
            int userId)
        {
            var existingUser =
                await _userRepository.GetByRestaurantNameAsync(
                    restaurantName.Trim());

            return existingUser is not null && existingUser.Id != userId;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user is null)
            {
                return false;
            }

            _userRepository.Delete(user);
            await _userRepository.SaveChangesAsync();

            return true;
        }

        private static UserResponse ToResponse(User user)
        {
            return new UserResponse
            {
                Id = user.Id,
                RestaurantName = user.RestaurantName,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Address = user.Address,
                PhoneNumber = user.PhoneNumber
            };
        }

        private static RestaurantResponse ToRestaurantResponse(User user)
        {
            return new RestaurantResponse
            {
                Id = user.Id,
                RestaurantName = user.RestaurantName,
                Address = user.Address,
                PhoneNumber = user.PhoneNumber
            };
        }
    }
}