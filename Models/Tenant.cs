namespace SaaSApp.API.Models
{
    public class Tenant
    {
        public int TenantId { get; set; }
        public string TenantName { get; set; } = default!;
        public string ConnectionString { get; set; } = default!;
        public bool IsActive { get; set; } = true;
    }
}
