using ApiRestaurantes.Entities;

namespace ApiRestaurantes.Repositories.Interfaces
{
    public interface ICategoryRepository
    {
        Task<List<Category>> GetByUserIdAsync(int userId);

        Task<Category?> GetByIdAsync(int id);

        Task AddAsync(Category category);

        void Delete(Category category);

        Task SaveChangesAsync();
    }
}
