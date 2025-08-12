using Shop.Data.Dtos.UserDtos;

namespace Shop.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryResponseDto>> GetAllAsync();
        Task<UserResponseDto?> GetByIdAsync(int id);
        Task<UserResponseDto> CreateAsync(UserRequestDto user);
        Task<UserResponseDto?> UpdateAsync(int id, UserRequestDto user);
        Task<UserResponseDto?> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
