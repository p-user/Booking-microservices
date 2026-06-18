using Booking.BuildingBlocks.Core.Data;
using Booking.BuildingBlocks.Core.Data.Interceptors;
using Booking.MultiTenancy.EFCore;
using Booking.MultiTenancy.Extensions;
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
            services.AddMultiTenancy();

            services.AddScoped<AuditSaveChangesInterceptor>();
            services.AddScoped<TenantSaveChangesInterceptor>();

            services.AddDbContext<RoomServiceDbContext>((sp, options) =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));

                var auditInterceptor = sp.GetRequiredService<AuditSaveChangesInterceptor>();
                var tenantInterceptor = sp.GetRequiredService<TenantSaveChangesInterceptor>();

                options.AddInterceptors(auditInterceptor, tenantInterceptor);
            });

            services.AddScoped<IDbContext>(sp => sp.GetRequiredService<RoomServiceDbContext>());

            return services;

        }




    }
}
