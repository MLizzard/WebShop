using Shop.Data.Dtos.CategoryDtos;

namespace Shop.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryResponseDto>> GetAllAsync();
        Task<CategoryResponseDto?> GetByIdAsync(int id);
        Task<CategoryResponseDto> CreateAsync(CategoryRequestDto user);
        Task<CategoryResponseDto?> UpdateAsync(int id, CategoryRequestDto user);
        Task<CategoryResponseDto?> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
