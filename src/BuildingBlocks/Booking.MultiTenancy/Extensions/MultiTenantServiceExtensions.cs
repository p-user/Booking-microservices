using Booking.MultiTenancy.Authorization;
using Booking.MultiTenancy.Core;
using Booking.MultiTenancy.Middleware;
using Booking.MultiTenancy.Resolution;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Booking.MultiTenancy.Extensions
{
    public static class MultiTenantServiceExtensions
    {
        public static IServiceCollection AddMultiTenancy(this IServiceCollection services)
        {
            services.AddScoped<ITenantContext, TenantContext>();

            // Resolvers (order matters - first successful wins)
            services.AddScoped<ITenantResolver, HeaderTenantResolver>();
            services.AddScoped<ITenantResolver, JwtTenantResolver>();
            services.AddTenantAuthorization();
            services.AddScoped<IAdminTenantService, HttpAdminTenantService>();

            //services.AddHttpClient<IAdminTenantService, HttpAdminTenantService>()
            //        .ConfigureHttpClient((sp, client) =>
            //        {
            //            // Use Aspire service discovery
            //            client.BaseAddress = new Uri("http://admin-service");
            //        });

            return services;
        }


        public static IApplicationBuilder UseMultiTenancy(this IApplicationBuilder app)
        {
            app.UseMiddleware<TenantResolutionMiddleware>();
            return app;
        }
    }
}
