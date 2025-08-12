using Shop.Data.Dtos.CategoryDtos;
using Shop.Data.Mappers;
using Shop.Data.Models;
using Shop.Data.Repositories;

namespace Shop.Services.Impl
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;
        private readonly CategoryMapper categoryMapper;

        public CategoryService(ICategoryRepository repository, CategoryMapper mapper)
        {
            _repository = repository;
            categoryMapper = mapper;
        }

        public async Task<CategoryResponseDto> CreateAsync(CategoryRequestDto requestCategory)
        {
            Category category = await _repository.AddAsynс(
                categoryMapper.MapToEntity(requestCategory));
            return categoryMapper.MapToDto(category);
        }

        public async Task<CategoryResponseDto?> DeleteAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);
            if (category == null)
            {
                return null;
            }
            if (category.Products != null)
            {
                throw new ArgumentException("Not empty category");
            }
            Category? deletedCategory = await _repository.DeleteAsync(id);
            return categoryMapper.MapToDto(category);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _repository.GetByIdAsync(id) != null;
        }

        public async Task<IEnumerable<CategoryResponseDto>> GetAllAsync()
        {
            var list = await _repository.GetAllAsync();
            return list.Select(u => categoryMapper.MapToDto(u));
        }

        public async Task<CategoryResponseDto?> GetByIdAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);
            if (category == null)
            {
                return null;
            }
            return categoryMapper.MapToDto(category);
        }

        public async Task<CategoryResponseDto?> UpdateAsync(int id, CategoryRequestDto requestCategory)
        {
            Category category = categoryMapper.MapToEntity(requestCategory);
            var updatedCategory = await _repository.UpdateAsync(id, category);
            if (updatedCategory == null)
            {
                return null;
            }
            return categoryMapper.MapToDto(updatedCategory);
        }
    }
}
