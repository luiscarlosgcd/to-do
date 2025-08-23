using LC.ToDo.API.DTOs.Configurations;

namespace LC.ToDo.API.Extensions
{
    internal static class ConfigurationExtensions
    {
        internal static string ObtenerConnectionString(this IConfiguration configuration)
        {
            return configuration.GetConnectionString("ToDo") 
                ?? throw new InvalidOperationException("Falta configuracion de conexion para base de datos.");
        }

        internal static ApiConfigurationDto ObtenerConfiguracion(this IConfiguration configuration)
        {
            return new ApiConfigurationDto {
                ConnectionString = configuration.ObtenerConnectionString()
            };
        }
    }
}
