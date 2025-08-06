using Shop.Data.Dtos.UserDtos;
using Shop.Data.Mappers;
using Shop.Data.Models;
using Shop.Data.Repositories;
using Shop.Exceptions;

namespace Shop.Services.Impl
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly UserMapper userMapper;

        public UserService(IUserRepository repository, UserMapper mapper)
        {
            _repository = repository;
            userMapper = mapper;
        }
        public async Task<UserResponseDto> CreateAsync(UserRequestDto requestUser)
        {
            if (await _repository.GetByLoginAsync(requestUser.Login) != null)
            {
                throw new LoginException("Login is alreay in use");
            }
            User user = await _repository.AddAsynс(userMapper.MapToEntity(requestUser));
            return userMapper.MapToDto(user);  
        }

        public async Task<UserResponseDto?> DeleteAsync(int id)
        {
            User? user = await _repository.DeleteAsync(id);
            if (user == null)
            {
                return null;
            }
            return userMapper.MapToDto(user);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _repository.GetByIdAsync(id) != null;
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllAsync()
        {
            var list = await _repository.GetAllAsync();
            return list.Select(u => userMapper.MapToDto(u));
        }

        public async Task<UserResponseDto?> GetByIdAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);
            if (user == null)
            {
                return null;
            }
            return userMapper.MapToDto(user);
        }

        public async Task<UserResponseDto?> UpdateAsync(int id, UserRequestDto requestUser)
        {
            User user = userMapper.MapToEntity(requestUser);
            var updatedUser = await _repository.UpdateAsync(id, user);
            if (updatedUser == null)
            {
                return null;
            }
            return userMapper.MapToDto(updatedUser);
        }
    }
}
