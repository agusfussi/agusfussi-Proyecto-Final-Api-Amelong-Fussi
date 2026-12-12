using ApiRestaurantes.Entities;

namespace ApiRestaurantes.Repositories.Interfaces
{
    public interface IProductRepository
    {
        List<Product> GetByUserId(
            int userId,
            int? categoryId,
            bool? featured,
            bool? discounted,
            bool? happyHour);

        Product? GetById(int id);

        Product Add(Product product);

        bool Update(Product product);

        bool Delete(int id);
    }
}
