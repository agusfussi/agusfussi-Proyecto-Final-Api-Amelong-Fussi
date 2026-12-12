using ApiRestaurantes.Data;
using ApiRestaurantes.Entities;
using ApiRestaurantes.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiRestaurantes.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<List<Category>> GetByUserIdAsync(int userId)
        {
            return _context.Categories
                .Where(category => category.UserId == userId)
                .ToListAsync();
        }

        public Task<Category?> GetByIdAsync(int id)
        {
            return _context.Categories
                .FirstOrDefaultAsync(category => category.Id == id);
        }

        public async Task AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
        }

        public void Delete(Category category)
        {
            _context.Categories.Remove(category);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
