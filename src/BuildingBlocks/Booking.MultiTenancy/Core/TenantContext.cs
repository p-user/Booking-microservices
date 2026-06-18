namespace Booking.MultiTenancy.Core
{


    public class TenantContext : ITenantContext
    {
        public Guid TenantId { get; private set; }
        public string? TenantName { get; private set; }
        public TenantInfo? CurrentTenant { get; private set; }
        public bool IsTenantResolved => TenantId != Guid.Empty;

        public void SetTenant(TenantInfo tenant)
        {
            CurrentTenant = tenant;
            TenantId = tenant.Id;
            TenantName = tenant.Name;
        }
    }
}
