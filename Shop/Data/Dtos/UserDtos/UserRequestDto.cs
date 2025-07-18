using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Shop.Data.Dtos.UserDtos
{
    public class UserRequestDto
    {
        public string Login { get; set; }
        public string Password { get; set; }
    }
}
