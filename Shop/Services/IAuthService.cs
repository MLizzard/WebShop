using Shop.Data.Dtos.AuthDtos;

namespace Shop.Services
{
    public interface IAuthService
    {
        Task<AuthResult> RegisterAsync(RegisterDto model);
        Task<AuthResult> LoginAsync(LoginDto model);
    }

    public class AuthResult
    {
        public bool Succeeded { get; init; }
        public string? Token { get; init; }
        public IEnumerable<string>? Errors { get; init; }

        public static AuthResult Success(string? token = null)
            => new() { Succeeded = true, Token = token };

        public static AuthResult Failure(IEnumerable<string> errors)
            => new() { Succeeded = false, Errors = errors };
    }
}
