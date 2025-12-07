using HexagonalLibrary.Application.Mediatr.Commands.AuthorCommands;
using HexagonalLibrary.Application.Mediatr.Handlers.Read.AuthorQueryHandlers;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace HexagonalLibrary.Application.DependencyResolvers
{
    public static class ApplicationServiceRegistration
    {
        public static void AddApplicationServices(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();

            services.AddAutoMapper(assembly);

            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assembly);

            });

        }
    }
}