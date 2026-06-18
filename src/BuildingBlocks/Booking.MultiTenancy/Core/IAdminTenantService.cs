namespace Booking.MultiTenancy.Core
{

    public interface IAdminTenantService
    {
        Task<TenantInfo?> GetTenantAsync(Guid tenantId, CancellationToken ct = default);
        Task<TenantInfo?> GetTenantByNameAsync(string name, CancellationToken ct = default);
    }
}
