using Shop.Data.Dtos.ProductDtos;

namespace Shop.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponseDto>> GetAllAsync();
        Task<ProductResponseDto?> GetByIdAsync(int id);
        Task<ProductResponseDto> CreateAsync(ProductRequestDto product);
        Task<ProductResponseDto?> UpdateAsync(int id, ProductRequestDto product);
        Task<ProductResponseDto?> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
