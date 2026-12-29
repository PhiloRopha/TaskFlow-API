
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace TaskFlow_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddOpenApi();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.MapGet("/health", () =>
            {
                return Results.Ok(new
                {
                    status = 200,
                    message = "Request Recieved",
                    time = DateTime.Now
                });
            });

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
