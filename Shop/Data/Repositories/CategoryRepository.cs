using Microsoft.EntityFrameworkCore;
using Shop.Data.Models;

namespace Shop.Data.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly ApplicationContext _context;

        public CategoryRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<Category> AddAsynс(Category category)
        {
            await _context.categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<Category?> DeleteAsync(int id)
        {
            Category? category = await _context.categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null)
            {
                return null;
            }
            _context.categories.Remove(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            var categories = await _context.categories.ToListAsync();
            return categories;
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            var category = await _context.categories.FirstOrDefaultAsync(x => x.Id == id);
            return category;
        }

        public async Task<Category?> GetByNameAsync(string name)
        {
            var category = await _context.categories.FirstOrDefaultAsync(x => x.Name == name);
            return category;
        }

        public async Task<Category?> UpdateAsync(int id, Category category)
        {
            var existingCategory = await _context.categories.FirstOrDefaultAsync(x =>x.Id == id);
            if (existingCategory == null)
            {
                return null;
            }

            existingCategory.Name = category.Name;

            await _context.SaveChangesAsync();
            return existingCategory;
        }
    }
}
