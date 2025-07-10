using System.Text.RegularExpressions;
using Shop.Controllers;

namespace Shop
{
    public class Program
    {
        public static void Main(string[] args)
        {
            UsersController usersController = new UsersController();

            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();
            app.UseStaticFiles();

            app.MapGet("/", () => "Hello World!");
            app.MapGet("/s", () => "erfwefwe");

            app.Run(
                async context =>
                {
                    var response = context.Response;
                    var request = context.Request;
                    var path = request.Path;

                    string expressionForNumber = "^/api/users/([0-9]$)";

                    if (path == "/")
                    {
                        response.ContentType = "text/html; charset=utf-8";
                        await response.SendFileAsync("html/index.html");
                    }

                    if (path == "/api/users" && request.Method == "GET")
                    {
                        await usersController.GetAllAsync(response);
                    }
                    else if (Regex.IsMatch(path, expressionForNumber) && request.Method == "GET")
                    {
                        int id = int.Parse(path.Value?.Split('/')[3]);
                        await usersController.GetByIdAsync(response, id);
                    }
                    else if (path == "/api/users" && request.Method == "POST")
                    {
                        await usersController.CreateAsync(response, request);
                    }
                    else if (path == "/api/users" && request.Method == "PUT")
                    {
                        await usersController.UpdateAsync(response, request);
                    }
                    else if (Regex.IsMatch(path, expressionForNumber) && request.Method == "DELETE")
                    {
                        int id = int.Parse(path.Value?.Split('/')[3]);
                        await usersController.GetByIdAsync(response, id);
                    }
                });

            app.Run();
        }
    }
}