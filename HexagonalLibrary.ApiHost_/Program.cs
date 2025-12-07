using HexagonalLibrary.Application.DependencyResolvers;
using HexagonalLibrary.Persistence.DependencyResolvers;
using HexagonalLibrary.WebApi.Controllers;

namespace HexagonalLibrary.ApiHost_
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddPersistenceServices(builder.Configuration);
            builder.Services.AddApplicationServices();

            builder.Services.AddControllers()
            .AddApplicationPart(typeof(AuthorController).Assembly);

            builder.Services.AddControllers()
            .AddApplicationPart(typeof(BookController).Assembly);
            builder.Services.AddControllers()
            .AddApplicationPart(typeof(BookTagController).Assembly);
            builder.Services.AddControllers()
            .AddApplicationPart(typeof(CategoryController).Assembly);
            builder.Services.AddControllers()
            .AddApplicationPart(typeof(TagController).Assembly);
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
