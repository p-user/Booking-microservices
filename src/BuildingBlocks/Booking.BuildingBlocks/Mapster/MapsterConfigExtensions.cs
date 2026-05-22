using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Booking.BuildingBlocks.Mapster
{
    public static class MapsterConfigExtensions
    {
        public static IServiceCollection AddMapster(this IServiceCollection services, Assembly assembly)
        {
            var config = TypeAdapterConfig.GlobalSettings;

            config.Scan(assembly);

            services.AddSingleton(config);
            services.AddScoped<IMapper, ServiceMapper>();

            return services;
        }

    }

}
