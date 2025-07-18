using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Shop.Controllers;
using Shop.Data;
using Shop.Data.Mappers;
using Shop.Data.Repositories;
using Shop.Services;

namespace Shop
{
    public class Program
    {
        public static void Main(string[] args)
        {

            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<UserMapper>();
            builder.Services.AddControllers();

            builder.Services.AddDbContext<ApplicationContext>(options =>
                options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection")));

            var app = builder.Build();
            app.UseStaticFiles();

            app.MapControllers();

            app.Run();
        }
    }
}