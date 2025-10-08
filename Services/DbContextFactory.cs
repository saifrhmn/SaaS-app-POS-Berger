using Microsoft.EntityFrameworkCore;
using SaaSApp.API.Data;

namespace SaaSApp.API.Services
{
    public class DbContextFactory
    {
        public TenantDbContext CreateTenantDbContext(string connectionString)
        {
            var options = new DbContextOptionsBuilder<TenantDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            return new TenantDbContext(options);
        }
    }
}
