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
        private readonly IPasswordHasher<User> _passwordHasher;

        public UserService(
            IUserRepository userRepository, 
            IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public List<RestaurantResponse> GetAllRestaurants()
        {
            var users = _userRepository.GetAll();

            return users.Select(ToRestaurantResponse).ToList();
        }

        public RestaurantResponse? GetRestaurantById(int id)
        {
            var user = _userRepository.GetById(id);

            return user is null ? null : ToRestaurantResponse(user);
        }

        public bool RegisterVisit(int restaurantId)
        {
            return _userRepository.IncrementVisitCount(restaurantId);
        }

        public VisitReportResponse? GetVisitReport(int restaurantId)
        {
            var user = _userRepository.GetById(restaurantId);

            if (user is null)
            {
                return null;
            }

            return new VisitReportResponse
            {
                RestaurantId = user.Id,
                RestaurantName = user.RestaurantName,
                VisitCount = user.VisitCount
            };
        }

        public UserResponse? GetById(int id)
        {
            var user = _userRepository.GetById(id);

            return user is null ? null : ToResponse(user);
        }

        public UserResponse? Register(
            RegisterUserRequest request)
        {
            var restaurantName = request.RestaurantName.Trim();

            var existingUser =
                _userRepository.GetByRestaurantName(restaurantName);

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

            _userRepository.Add(user);

            return ToResponse(user);
        }

        public UserResponse? Update(
            int id,
            UpdateUserRequest request)
        {
            var user = _userRepository.GetById(id);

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

            _userRepository.Update(user);

            return ToResponse(user);
        }

        // Indica si el nombre ya lo usa otro restaurante distinto al del usuario
        public bool IsRestaurantNameTaken(
            string restaurantName,
            int userId)
        {
            var existingUser =
                _userRepository.GetByRestaurantName(
                    restaurantName.Trim());

            return existingUser is not null && existingUser.Id != userId;
        }

        // Devuelve null si el restaurante no existe o la contraseña es incorrecta
        public User? Authenticate(string restaurantName, string password)
        {
            var user = _userRepository.GetByRestaurantName(
                restaurantName.Trim());

            if (user is null)
            {
                return null;
            }

            var verificationResult = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                password);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return user;
        }

        public bool Delete(int id)
        {
            return _userRepository.Delete(id);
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
