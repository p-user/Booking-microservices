namespace Booking.MultiTenancy.Core
{
    public interface ITenantContext
    {
        Guid TenantId { get; }
        string? TenantName { get; }
        TenantInfo? CurrentTenant { get; }
        bool IsTenantResolved { get; }
        void SetTenant(TenantInfo tenant);
    }
}
