using LC.ToDo.API.Contexts;
using LC.ToDo.API.DTOs.Configurations;
using Microsoft.EntityFrameworkCore;

namespace LC.ToDo.API.Extensions
{
    internal static class ServiceExtensions
    {
        internal static void ConfigureCors(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    builder => builder
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
            });
        }

        internal static IServiceCollection ConfigureContext(this IServiceCollection services, ApiConfigurationDto apiConfiguration)
        {
            services.AddDbContext<Context>(options =>
                options.UseSqlServer(apiConfiguration.ConnectionString));

            return services;
        }
    }
}
