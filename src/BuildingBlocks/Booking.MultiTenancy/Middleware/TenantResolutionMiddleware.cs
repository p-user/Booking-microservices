using Booking.MultiTenancy.Core;
using Booking.MultiTenancy.Resolution;
using Microsoft.AspNetCore.Http;

namespace Booking.MultiTenancy.Middleware
{

    public class TenantResolutionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IEnumerable<ITenantResolver> _resolvers;

        public TenantResolutionMiddleware(RequestDelegate next, IEnumerable<ITenantResolver> resolvers)
        {
            _next = next;
            _resolvers = resolvers;
        }

        public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
        {
            foreach (var resolver in _resolvers)
            {
                var tenant = await resolver.ResolveAsync(context);
                if (tenant != null && tenant.IsActive)
                {
                    tenantContext.SetTenant(tenant);
                    break;
                }
            }

            if (!tenantContext.IsTenantResolved && !IsAdminPath(context))
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsync("Tenant could not be resolved.");
                return;
            }

            await _next(context);
        }

        private static bool IsAdminPath(HttpContext context) =>
            context.Request.Path.StartsWithSegments("/admin", StringComparison.OrdinalIgnoreCase);
    }
}
