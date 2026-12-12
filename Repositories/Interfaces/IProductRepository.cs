using ApiRestaurantes.Entities;

namespace ApiRestaurantes.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetByUserIdAsync(
            int userId,
            int? categoryId,
            bool? featured,
            bool? discounted,
            bool? happyHour);

        Task<Product?> GetByIdAsync(int id);

        Task AddAsync(Product product);

        void Delete(Product product);

        Task SaveChangesAsync();
    }
}
