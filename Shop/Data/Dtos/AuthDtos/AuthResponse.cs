namespace Shop.Data.Dtos.AuthDtos
{
    public class AuthResponse
    {
        public string Token { get; set; }
        public DateTime Expiration { get; set; }
    }
}
