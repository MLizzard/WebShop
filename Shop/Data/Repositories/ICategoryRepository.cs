using Shop.Data.Models;

namespace Shop.Data.Repositories
{
    public interface ICategoryRepository
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<Category> AddAsynс(Category category);
        Task<Category?> GetByIdAsync(int id);
        Task<Category?> UpdateAsync(int id, Category category);
        Task<Category?> DeleteAsync(int id);
        Task<Category?> GetByNameAsync(String name);
    }
}
