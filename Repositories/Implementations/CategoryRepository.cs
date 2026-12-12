using ApiRestaurantes.Data;
using ApiRestaurantes.Entities;
using ApiRestaurantes.Repositories.Interfaces;

namespace ApiRestaurantes.Repositories.Implementations
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationDbContext _context;

        public CategoryRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Category> GetByUserId(int userId)
        {
            return _context.Categories
                .Where(category => category.UserId == userId)
                .ToList();
        }

        public Category? GetById(int id)
        {
            return _context.Categories
                .FirstOrDefault(category => category.Id == id);
        }

        public Category Add(Category category)
        {
            _context.Categories.Add(category);
            _context.SaveChanges();

            return category;
        }

        // Devuelve false si no existe
        public bool Update(Category category)
        {
            var existingCategory = _context.Categories
                .FirstOrDefault(item => item.Id == category.Id);

            if (existingCategory is null)
            {
                return false;
            }

            existingCategory.Name = category.Name;

            _context.SaveChanges();

            return true;
        }

        // Devuelve false si no existe
        public bool Delete(int id)
        {
            var category = _context.Categories
                .FirstOrDefault(item => item.Id == id);

            if (category is null)
            {
                return false;
            }

            _context.Categories.Remove(category);
            _context.SaveChanges();

            return true;
        }
    }
}
