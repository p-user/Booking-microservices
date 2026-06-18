namespace Booking.MultiTenancy.Core
{
    public class TenantInfo
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? ConnectionString { get; set; } // for per-DB strategy later
        public string? Domain { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
