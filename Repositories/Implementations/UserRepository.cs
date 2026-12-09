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

		public Task<User?> GetByIdAsync(int id)
		{
			return _context.Users
				.FirstOrDefaultAsync(user => user.Id == id);
		}

		public Task<User?> GetByRestaurantNameAsync(string restaurantName)
		{
			return _context.Users
				.FirstOrDefaultAsync(user =>
					user.RestaurantName == restaurantName);
		}

		public Task<List<User>> GetAllAsync()
		{
			return _context.Users.ToListAsync();
		}

		public async Task AddAsync(User user)
		{
			await _context.Users.AddAsync(user);
		}

		public void Delete(User user)
		{
			_context.Users.Remove(user);
		}

		public async Task SaveChangesAsync()
		{
			await _context.SaveChangesAsync();
		}
	}
}