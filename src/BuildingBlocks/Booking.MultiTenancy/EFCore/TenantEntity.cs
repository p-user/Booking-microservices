namespace Booking.MultiTenancy.EFCore
{
    public abstract class TenantEntity
    {
        public Guid TenantId { get; set; }

    }
}
