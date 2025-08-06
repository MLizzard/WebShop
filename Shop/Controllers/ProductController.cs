using Microsoft.AspNetCore.Mvc;
using Shop.Data.Dtos.ProductDtos;
using Shop.Data.Dtos.UserDtos;
using Shop.Services;
using Shop.Services.Impl;

namespace Shop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService productService;

        public ProductController(IProductService service)
        {
            productService = service;
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(ProductRequestDto product)
        {
            if (product == null)
            {
                return BadRequest();
            }
            var productResponse = await productService.CreateAsync(product);
            return Ok(productResponse);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var users = await productService.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            ProductResponseDto? found = await productService.GetByIdAsync(id);

            if (found == null)
            {
                return NotFound(new { message = $"Продукт не найден с ID = {id}" });
            }

            return Ok(found);
        }

        [HttpPut("{id}")]
        public async Task UpdateAsync(int id, ProductRequestDto requestProduct)
        {
            if (requestProduct == null)
            {
                Response.StatusCode = 400;
                await Response.WriteAsJsonAsync(new { message = "Not valid data" });
            }

            ProductResponseDto? updatedUser = await productService.UpdateAsync(id, requestProduct);

            if (updatedUser == null)
            {
                Response.StatusCode = 400;
                await Response.WriteAsJsonAsync(new { message = "Product does not exist" });
            }

            await Response.WriteAsJsonAsync(requestProduct);
        }

        [HttpDelete("{id}")]
        public async Task DeleteByIdAsync(int id)
        {
            ProductResponseDto? found = await productService.DeleteAsync(id);

            if (found == null)
            {
                Response.StatusCode = 400;
                await Response.WriteAsJsonAsync(
                    new { message = $"Продукт не найден с ID = {id}" });
            }
            await Response.WriteAsJsonAsync(found);
        }
    }
}
