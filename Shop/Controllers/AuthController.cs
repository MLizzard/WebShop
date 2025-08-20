using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Shop.Data.Dtos.AuthDtos;
using Shop.Data.Models;
using Shop.Services;

namespace Shop.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService authService;

        public AuthController(IAuthService authService)
        {
            this.authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto model)
        {
            var result = await authService.RegisterAsync(model);

            return result.Succeeded
                ? Ok(new { Message = "User registered successfully" })
                : BadRequest(result.Errors);
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login(LoginDto model)
        {
            var result = await authService.LoginAsync(model);

            return result.Succeeded
                ? Ok (new { Token = result.Token})
                : BadRequest(result.Errors);
        }
    }
}
