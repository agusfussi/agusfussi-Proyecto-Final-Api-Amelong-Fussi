using ApiRestaurantes.Data;
using ApiRestaurantes.Entities;
using ApiRestaurantes.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApiRestaurantes.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Cada filtro se aplica solo si viene con valor
        public Task<List<Product>> GetByUserIdAsync(
            int userId,
            int? categoryId,
            bool? featured,
            bool? discounted,
            bool? happyHour)
        {
            var query = _context.Products
                .Include(product => product.Category)
                .Include(product => product.User)
                .Where(product => product.UserId == userId);

            if (categoryId is not null)
            {
                query = query.Where(product =>
                    product.CategoryId == categoryId);
            }

            if (featured is not null)
            {
                query = query.Where(product =>
                    product.Featured == featured);
            }

            if (discounted is not null)
            {
                query = query.Where(product =>
                    product.Discount > 0 == discounted);
            }

            if (happyHour is not null)
            {
                query = query.Where(product =>
                    product.HasHappyHour == happyHour);
            }

            return query.ToListAsync();
        }

        public Task<Product?> GetByIdAsync(int id)
        {
            return _context.Products
                .Include(product => product.Category)
                .Include(product => product.User)
                .FirstOrDefaultAsync(product => product.Id == id);
        }

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
        }

        public void Delete(Product product)
        {
            _context.Products.Remove(product);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
