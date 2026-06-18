using Booking.MultiTenancy.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

namespace Booking.MultiTenancy.EFCore
{
    public static class DbContextExtensions
    {
        public static DbContextOptionsBuilder UseMultiTenancy(this DbContextOptionsBuilder options,
            IServiceProvider serviceProvider)
        {
            var tenantContext = serviceProvider.GetRequiredService<ITenantContext>();
            // Add interceptor
            options.AddInterceptors(new TenantSaveChangesInterceptor(tenantContext));
            return options;
        }
    }
}
