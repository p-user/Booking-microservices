using Booking.MultiTenancy.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Booking.MultiTenancy.Authorization
{
    public static class TenantAuthorizationExtensions
    {
        public static IServiceCollection AddTenantAuthorization(this IServiceCollection services)
        {
            services.AddAuthorizationCore(options =>
            {
                // Policy: Must be authenticated + tenant resolved
                options.AddPolicy("TenantUser", policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireClaim("tenant_id");           // From JWT
                    policy.RequireAssertion(context =>
                    {
                        var httpContext = context.Resource as HttpContext;
                        var tenantContext = httpContext?.RequestServices.GetService<ITenantContext>();
                        return tenantContext?.IsTenantResolved == true;
                    });
                });

                // Policy for Hotel Admin users
                options.AddPolicy("TenantAdmin", policy =>
                {
                    policy.RequireAuthenticatedUser();
                    policy.RequireRole("TenantAdmin");
                    policy.RequireClaim("tenant_id");
                });

                // Super Admin (platform level, AdminService only)
                options.AddPolicy("PlatformAdmin", policy =>
                {
                    policy.RequireRole("PlatformAdmin");
                });
            });

            return services;
        }
    }
}
