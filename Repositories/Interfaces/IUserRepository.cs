using ApiRestaurantes.Entities;

namespace ApiRestaurantes.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int id);

        Task<User?> GetByRestaurantNameAsync(string restaurantName);

        Task<List<User>> GetAllAsync();

        Task AddAsync(User user);

        void Delete(User user);

        Task SaveChangesAsync();
    }
}