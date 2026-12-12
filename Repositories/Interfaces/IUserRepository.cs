using ApiRestaurantes.Entities;

namespace ApiRestaurantes.Repositories.Interfaces
{
    public interface IUserRepository
    {
        List<User> GetAll();

        User? GetById(int id);

        bool IncrementVisitCount(int id);

        User? GetByRestaurantName(string restaurantName);

        User Add(User user);

        bool Update(User user);

        bool Delete(int id);
    }
}
