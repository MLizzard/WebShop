using Microsoft.AspNetCore.Mvc;
using Shop.Data.Models;
using Shop.Data.Dtos.UserDtos;
using Shop.Services;

namespace Shop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService userService;

        public UsersController(IUserService service)
        {
            userService = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync() 
        {
            var users = await userService.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            UserResponseDto? found = await userService.GetByIdAsync(id);

            if (found == null)
            {
                return NotFound(new { message = $"Пользователь не найден с ID = {id}" });
            }

            return Ok(found);
        }

        [HttpPost]
        public async Task CreateAsync()
        {
            try
            {
                var new_user = await Request.ReadFromJsonAsync<UserRequestDto>();

                if (new_user == null)
                {
                    throw new Exception("Not valid data");
                }
                await userService.CreateAsync(new_user);
                Response.StatusCode = 201;
                await Response.WriteAsJsonAsync(new_user);
            }
            catch (Exception ex)
            {
                Response.StatusCode = 400;
                await Response.WriteAsJsonAsync(new { message = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task UpdateAsync(int id)
        {
            var requestUser = await Request.ReadFromJsonAsync<UserRequestDto>();

            if (requestUser == null)
            {
                Response.StatusCode = 400;
                await Response.WriteAsJsonAsync(new { message = "Not valid data" });
            }

            UserResponseDto? updatedUser = await userService.UpdateAsync(id, requestUser);

            if (updatedUser == null)
            {
                Response.StatusCode = 400;
                await Response.WriteAsJsonAsync(new { message = "User does not exist" });
            }

            await Response.WriteAsJsonAsync(requestUser);
        }

        [HttpDelete("{id}")]
        public async Task DeleteByIdAsync(int id)
        {
            UserResponseDto? found = await userService.DeleteAsync(id);

            if (found == null)
            {
                Response.StatusCode = 400;
                await Response.WriteAsJsonAsync(
                    new { message = $"Пользователь не найден с ID = {id}" });
            }
            await Response.WriteAsJsonAsync(found);
        }
}
}
