using System.Xml;
using Shop.Data.Dtos.CategoryDtos;
using Shop.Data.Models;

namespace Shop.Data.Mappers
{
    public class CategoryMapper
    {
        public Category MapToEntity(CategoryRequestDto dto)
        {
            Category category = new Category();
            category.Name = dto.Name;
            return category;
        }
        public CategoryResponseDto MapToDto(Category category)
        {
            CategoryResponseDto dto = new CategoryResponseDto();
            dto.Name = category.Name;
            dto.Id = category.Id;
            return dto;
        }
    }
}
