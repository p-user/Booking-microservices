using Booking.MultiTenancy.Core;
using Microsoft.AspNetCore.Http;

namespace Booking.MultiTenancy.Resolution
{
    public interface ITenantResolver
    {

        Task<TenantInfo?> ResolveAsync(HttpContext context);
    }
}
