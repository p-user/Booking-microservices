using Booking.MultiTenancy.Core;
using System.Net.Http.Json;

namespace Booking.MultiTenancy.Resolution
{
    public class HttpAdminTenantService : IAdminTenantService
    {
        private readonly HttpClient _httpClient;

        public HttpAdminTenantService(HttpClient httpClient)
        {
            _httpClient = httpClient; // Configured with service discovery / YARP
        }

        public async Task<TenantInfo?> GetTenantAsync(Guid tenantId, CancellationToken ct = default)
        {
            var response = await _httpClient.GetAsync($"/admin/api/tenants/{tenantId}", ct);
            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<TenantInfo>(ct);
        }

        public async Task<TenantInfo?> GetTenantByNameAsync(string name, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
