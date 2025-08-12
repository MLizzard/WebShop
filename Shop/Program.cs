using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Shop.Controllers;
using Shop.Data;
using Shop.Data.Mappers;
using Shop.Data.Repositories;
using Shop.Services;
using Shop.Services.Impl;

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
            builder.Services.AddScoped<IProductRepository, ProductRepository>();
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<ProductMapper>();
            builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
            builder.Services.AddScoped<ICategoryService, CategoryService>();
            builder.Services.AddScoped<CategoryMapper>();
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