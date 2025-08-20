using Shop.Data.Dtos.UserDtos;
using Shop.Data.Models;

namespace Shop.Data.Mappers
{
    public class UserMapper
    {
        public User MapToEntity(UserRequestDto dto)
        {
            User user = new User();
            //user.Login = dto.Login;
            //user.Password = dto.Password;
            return user;
        }

        public UserResponseDto MapToDto(User user)
        {
            UserResponseDto dto = new UserResponseDto();
            //dto.Login = user.Login;
            //dto.Password = user.Password;
            //dto.Id = user.Id;
            return dto;
        }
    }
}
