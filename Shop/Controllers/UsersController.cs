using Shop.Models;

namespace Shop.Controllers
{
    public class UsersController
    {
        private List<User> _users;
        private int _lastId = 1;

        public UsersController()
        {
            _users = new();
            GetUsersFromSource();
        }

        private void GetUsersFromSource()
        {
            _users.Add(new User() { Id = GetNextId().ToString(), Login = "log1", Password = "1111" });
            _users.Add(new User() { Id = GetNextId().ToString(), Login = "log2", Password = "2222" });
            _users.Add(new User() { Id = GetNextId().ToString(), Login = "log3", Password = "3333" });
        }

        private int GetNextId() => _lastId++;

        public async Task GetAllAsync(HttpResponse response) 
        {
            await response.WriteAsJsonAsync(_users);
        }

        public async Task GetByIdAsync(HttpResponse response, int id)
        {
            User? found = _users.FirstOrDefault(x => x.Id == id.ToString());

            if (found == null)
            {
                response.StatusCode = 404;
                await response.WriteAsJsonAsync(new { message = $"Пользователь не найден с ID = {id}" });
            }

            await response.WriteAsJsonAsync(found);
        }

        public async Task CreateAsync(HttpResponse response, HttpRequest request)
        {
            try
            {
                var new_user = await request.ReadFromJsonAsync<User>();

                if (new_user == null)
                {
                    throw new Exception("Not valid data");
                }

                new_user.Id = GetNextId().ToString();
                _users.Add(new_user);
                await response.WriteAsJsonAsync(new_user);
            }
            catch (Exception ex)
            {
                response.StatusCode = 400;
                await response.WriteAsJsonAsync(new { message = ex.Message });
            }
        }

        public async Task UpdateAsync(HttpResponse response, HttpRequest request)
        {
            try
            {
                var request_user = await request.ReadFromJsonAsync<User>();

                if (request_user == null)
                {
                    throw new Exception("Not valid data");
                }

                User? found_user = _users.FirstOrDefault(x => x.Id == request_user.Id);

                if (found_user == null)
                {
                    throw new Exception("User not found");
                }

                found_user.Login = request_user.Login;
                found_user.Password = request_user.Password;

                await response.WriteAsJsonAsync(request_user);
            }
            catch (Exception ex)
            {
                response.StatusCode = 400;
                await response.WriteAsJsonAsync(new { message = ex.Message });
            }
        }

        public async Task DeleteByIdAsync(HttpResponse response, int id)
        {
            try
            {
                User? found = _users.FirstOrDefault(x => x.Id == id.ToString());

                if (found == null)
                    throw new Exception($"Пользователь не найден с ID = {id}");

                _users.Remove(found);
                await response.WriteAsJsonAsync(found);
            }
            catch (Exception ex)
            {
                response.StatusCode = 400;
                await response.WriteAsJsonAsync(new { message = ex.Message });
            }
        }
}
}
