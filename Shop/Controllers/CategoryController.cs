using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Data.Dtos.CategoryDtos;
using Shop.Data.Dtos.ProductDtos;
using Shop.Data.Repositories;
using Shop.Services;
using Shop.Services.Impl;

namespace Shop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService categoryService;

        public CategoryController(ICategoryService service)
        {
            categoryService = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(CategoryRequestDto category)
        {
            if (category == null)
            {
                return BadRequest();
            }
            var categoryResponse = await categoryService.CreateAsync(category);
            return Ok(categoryResponse);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var categories = await categoryService.GetAllAsync();
            return Ok(categories);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            CategoryResponseDto? found = await categoryService.GetByIdAsync(id);

            if (found == null)
            {
                return NotFound(new { message = $"Category Not found with {id}" });
            }

            return Ok(found);
        }

        [HttpPut("{id}")]
        public async Task UpdateAsync(int id, CategoryRequestDto requestCategory)
        {
            if (requestCategory == null)
            {
                Response.StatusCode = 400;
                await Response.WriteAsJsonAsync(new { message = "Not valid data" });
            }

            CategoryResponseDto? updatedCategory = await categoryService.UpdateAsync(id, requestCategory);

            if (updatedCategory == null)
            {
                Response.StatusCode = 400;
                await Response.WriteAsJsonAsync(new { message = "Category does not exist" });
            }

            await Response.WriteAsJsonAsync(requestCategory);
        }

        [HttpDelete("{id}")]
        public async Task DeleteByIdAsync(int id)
        {
            CategoryResponseDto? found = await categoryService.DeleteAsync(id);

            if (found == null)
            {
                Response.StatusCode = 400;
                await Response.WriteAsJsonAsync(
                    new { message = $"Category not found with ID = {id}" });
            }
            await Response.WriteAsJsonAsync(found);
        }
    }
}
