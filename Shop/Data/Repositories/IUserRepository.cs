using Shop.Data.Dtos.UserDtos;
using Shop.Data.Models;

namespace Shop.Data.Repositories
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User> AddAsynс(User user);
        Task<User?> GetByIdAsync(int id);
        Task<User?> UpdateAsync(int id, User user);
        Task<User?> DeleteAsync(int id);
        Task<User?> GetByLoginAsync(String login);
    }
}
