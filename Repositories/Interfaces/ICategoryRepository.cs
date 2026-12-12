using ApiRestaurantes.Entities;

namespace ApiRestaurantes.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        List<Category> GetByUserId(int userId);

        Category? GetById(int id);

        Category Add(Category category);

        bool Update(Category category);

        bool Delete(int id);
    }
}
