using SaaSApp.API.Data;
using SaaSApp.API.Models;
using Microsoft.EntityFrameworkCore;

namespace SaaSApp.API.Services
{
    // Simple service to lookup tenant connection string from Master DB
    public class TenantService
    {
        private readonly MasterDbContext _masterDbContext;

        public TenantService(MasterDbContext masterDbContext)
        {
            _masterDbContext = masterDbContext;
        }

        public string GetTenantConnection(string tenantName)
        {
            var tenant = _masterDbContext.Tenants
                .AsNoTracking()
                .FirstOrDefault(t => t.TenantName == tenantName && t.IsActive);

            if (tenant == null)
                throw new KeyNotFoundException($"Tenant '{tenantName}' not found or inactive.");

            return tenant.ConnectionString;
        }
    }
}
