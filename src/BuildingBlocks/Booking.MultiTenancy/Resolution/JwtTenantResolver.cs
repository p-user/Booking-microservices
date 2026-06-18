using Booking.MultiTenancy.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Booking.MultiTenancy.Resolution
{


    public class JwtTenantResolver : ITenantResolver
    {
        public async Task<TenantInfo?> ResolveAsync(HttpContext context)
        {
            var tenantIdClaim = context.User?.FindFirst("tenant_id")?.Value;
            if (string.IsNullOrWhiteSpace(tenantIdClaim) || !Guid.TryParse(tenantIdClaim, out var tenantId))
                return null;

            // Still validate with AdminTenantService
            var adminService = context.RequestServices.GetRequiredService<IAdminTenantService>();
            return await adminService.GetTenantAsync(tenantId);
        }
    }
}
