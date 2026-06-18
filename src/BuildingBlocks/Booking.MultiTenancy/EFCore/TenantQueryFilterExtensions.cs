using Booking.MultiTenancy.Core;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Booking.MultiTenancy.EFCore
{

    public static class TenantQueryFilterExtensions
    {
        public static void ApplyTenantFilters(this ModelBuilder modelBuilder, ITenantContext tenantContext)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(TenantEntity).IsAssignableFrom(entityType.ClrType))
                {
                    var parameter = Expression.Parameter(entityType.ClrType, "e");
                    var filter = Expression.Lambda(
                        Expression.Equal(
                            Expression.Property(parameter, nameof(TenantEntity.TenantId)),
                            Expression.Constant(tenantContext.TenantId)
                        ),
                        parameter);

                    entityType.SetQueryFilter(filter);
                }
            }
        }
    }
}
