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

        // Si un filtro viene en null, esa condición no filtra nada
        public List<Product> GetByUserId(
            int userId,
            int? categoryId,
            bool? featured,
            bool? discounted,
            bool? happyHour)
        {
            return _context.Products
                .Include(product => product.Category)
                .Include(product => product.User)
                .Where(product => product.UserId == userId)
                .Where(product => categoryId == null
                    || product.CategoryId == categoryId)
                .Where(product => featured == null
                    || product.Featured == featured)
                .Where(product => discounted == null
                    || (product.Discount > 0) == discounted)
                .Where(product => happyHour == null
                    || product.HasHappyHour == happyHour)
                .ToList();
        }

        public Product? GetById(int id)
        {
            return _context.Products
                .Include(product => product.Category)
                .Include(product => product.User)
                .FirstOrDefault(product => product.Id == id);
        }

        public Product Add(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();

            return product;
        }

        // Devuelve false si no existe
        public bool Update(Product product)
        {
            var existingProduct = _context.Products
                .FirstOrDefault(item => item.Id == product.Id);

            if (existingProduct is null)
            {
                return false;
            }

            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.CategoryId = product.CategoryId;
            existingProduct.Featured = product.Featured;
            existingProduct.Labels = product.Labels;
            existingProduct.RecommendedFor = product.RecommendedFor;
            existingProduct.Discount = product.Discount;
            existingProduct.HasHappyHour = product.HasHappyHour;

            _context.SaveChanges();

            return true;
        }

        // Devuelve false si no existe
        public bool Delete(int id)
        {
            var product = _context.Products
                .FirstOrDefault(item => item.Id == id);

            if (product is null)
            {
                return false;
            }

            _context.Products.Remove(product);
            _context.SaveChanges();

            return true;
        }
    }
}
