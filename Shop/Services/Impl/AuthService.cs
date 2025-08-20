using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Shop.Data.Dtos.AuthDtos;
using Shop.Data.Models;

namespace Shop.Services.Impl
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> userManager;
        private readonly IConfiguration configuration;

        public AuthService(UserManager<User> userManager, IConfiguration configuration)
        {
            this.userManager = userManager;
            this.configuration = configuration;
        }

        public async Task<AuthResult> RegisterAsync(RegisterDto model)
        {
            var user = new User
            {
                UserName = model.Username,
                Email = model.Email
            };

            var result = await userManager.CreateAsync(user, model.Password);

            if (result.Succeeded == false)
                return AuthResult.Failure(result.Errors.Select(e => e.Description));

            return AuthResult.Success();
        }

        public async Task<AuthResult> LoginAsync(LoginDto model)
        {
            var user = await userManager.FindByNameAsync(model.Username);
            if (user == null || !await userManager.CheckPasswordAsync(user, model.Password))
                return AuthResult.Failure(new[] { "Invalid Credentials" });

            var token = GenerateJwtToken(user);
            return AuthResult.Success(token);
        }

        private string GenerateJwtToken(User user)
        {
            var authclaims = new List<Claim>
            {
                new(ClaimTypes.Name, user.Email),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                configuration["JwtSettings:Key"]));

            var token = new JwtSecurityToken(
                issuer: configuration["JwtSettings:Issuer"],
                audience: configuration["JwtSettings:Audience"],
                expires: DateTime.Now.AddDays(Convert.ToDouble(configuration["JwtSettings:ExpireDays"])),
                claims: authclaims,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
                );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
