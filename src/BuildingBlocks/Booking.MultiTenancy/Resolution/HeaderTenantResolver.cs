using Booking.MultiTenancy.Core;
using Microsoft.AspNetCore.Http;

namespace Booking.MultiTenancy.Resolution
{

    public class HeaderTenantResolver : ITenantResolver
    {
        private readonly IAdminTenantService? _adminService;

        public async Task<TenantInfo?> ResolveAsync(HttpContext context)
        {
            var tenantIdStr = context.Request.Headers["X-Tenant-Id"].FirstOrDefault();
            if (string.IsNullOrWhiteSpace(tenantIdStr) || !Guid.TryParse(tenantIdStr, out var tenantId))
                return null;

            // In real app: lookup from cache or call Admin service
            return new TenantInfo { Id = tenantId, Name = "ResolvedTenant" };
        }
    }
}
