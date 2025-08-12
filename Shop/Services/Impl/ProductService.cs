using Shop.Data.Dtos.ProductDtos;
using Shop.Data.Mappers;
using Shop.Data.Models;
using Shop.Data.Repositories;

namespace Shop.Services.Impl
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly ICategoryRepository categoryRepository;
        private readonly ProductMapper productMapper;

        public ProductService(IProductRepository repository,
            ProductMapper mapper,
            ICategoryRepository categoryRepository)
        {
            _repository = repository;
            productMapper = mapper;
            this.categoryRepository = categoryRepository;
        }

        public async Task<ProductResponseDto> CreateAsync(ProductRequestDto requestProduct)
        {
            Product product = await _repository.AddAsynс(productMapper.MapToEntity(requestProduct));
            product.Category = await categoryRepository.GetByIdAsync(requestProduct.CategoryId);
            return productMapper.MapToDto(product);
        }

        public async Task<ProductResponseDto?> DeleteAsync(int id)
        {
            Product? product = await _repository.DeleteAsync(id);
            if (product == null)
            {
                return null;
            }
            return productMapper.MapToDto(product);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _repository.GetByIdAsync(id) != null;
        }

        public async Task<IEnumerable<ProductResponseDto>> GetAllAsync()
        {
            var list = await _repository.GetAllAsync();
            return list.Select(u => productMapper.MapToDto(u));
        }

        public async Task<ProductResponseDto?> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null)
            {
                return null;
            }
            return productMapper.MapToDto(product);
        }

        public async Task<ProductResponseDto?> UpdateAsync(int id, ProductRequestDto requestProduct)
        {
            Product product = productMapper.MapToEntity(requestProduct);
            var updatedProduct = await _repository.UpdateAsync(id, product);
            if (updatedProduct == null)
            {
                return null;
            }
            updatedProduct.Category = await categoryRepository.GetByIdAsync(requestProduct.CategoryId);
            return productMapper.MapToDto(updatedProduct);
        }
    }
}
