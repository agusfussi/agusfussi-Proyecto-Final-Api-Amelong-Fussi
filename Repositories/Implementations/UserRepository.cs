using ApiRestaurantes.Data;
using ApiRestaurantes.Entities;
using ApiRestaurantes.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiRestaurantes.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<User> GetAll()
        {
            return _context.Users.ToList();
        }

        public User? GetById(int id)
        {
            return _context.Users
                .FirstOrDefault(user => user.Id == id);
        }

        public bool IncrementVisitCount(int id)
        {
            // SQLite suma directamente para conservar las visitas simultáneas.
            var updatedRows = _context.Users
                .Where(user => user.Id == id)
                .ExecuteUpdate(update => update
                    .SetProperty(user => user.VisitCount, user => user.VisitCount + 1));

            return updatedRows == 1;
        }

        public User? GetByRestaurantName(string restaurantName)
        {
            return _context.Users
                .FirstOrDefault(user =>
                    user.RestaurantName == restaurantName);
        }

        public User Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();

            return user;
        }

        // Devuelve false si no existe
        public bool Update(User user)
        {
            var existingUser = _context.Users
                .FirstOrDefault(item => item.Id == user.Id);

            if (existingUser is null)
            {
                return false;
            }

            existingUser.RestaurantName = user.RestaurantName;
            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Address = user.Address;
            existingUser.PhoneNumber = user.PhoneNumber;
            existingUser.PasswordHash = user.PasswordHash;

            _context.SaveChanges();

            return true;
        }

        // Devuelve false si no existe
        public bool Delete(int id)
        {
            var user = _context.Users
                .FirstOrDefault(item => item.Id == id);

            if (user is null)
            {
                return false;
            }

            _context.Users.Remove(user);
            _context.SaveChanges();

            return true;
        }
    }
}
