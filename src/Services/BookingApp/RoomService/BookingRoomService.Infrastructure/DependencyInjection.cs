using Booking.BuildingBlocks.Core.Data;
using Booking.BuildingBlocks.Core.Data.Interceptors;
using BookingRoomService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BookingRoomService.Infrastructure
{
    public static class DependencyInjection
    {

        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddScoped<AuditSaveChangesInterceptor>();
            services.AddScoped<IDbContext>(sp =>sp.GetRequiredService<RoomServiceDbContext>());
            services.AddDbContext<RoomServiceDbContext>((sp, options) => 
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
                var interceptor = sp.GetRequiredService<AuditSaveChangesInterceptor>();
                options.AddInterceptors(interceptor);
            });
            return services;
        }



        
    }
}
