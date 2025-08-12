using Shop.Data.Dtos.ProductDtos;
using Shop.Data.Models;

namespace Shop.Data.Mappers
{
    public class ProductMapper
    {
        CategoryMapper categoryMapper;
        public ProductMapper(CategoryMapper mapper)
        {
            categoryMapper = mapper;
        }
        public Product MapToEntity(ProductRequestDto dto)
        {
            Product product = new Product();
            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.ImageUrl = dto.ImageUrl;
            product.CategoryId = dto.CategoryId;
            return product;
        }

        public ProductResponseDto MapToDto(Product product)
        {
            ProductResponseDto dto = new ProductResponseDto();
            dto.Name = product.Name;
            dto.Description = product.Description;
            dto.Price = product.Price;
            dto.StockQuantity = product.StockQuantity;
            dto.ImageUrl = product.ImageUrl;
            dto.Id = product.Id;
            dto.Category = categoryMapper.MapToDto(product.Category);
            return dto;
        }
    }
}
