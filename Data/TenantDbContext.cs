using Microsoft.EntityFrameworkCore;
using SaaSApp.API.Models;

namespace SaaSApp.API.Data
{
    public class TenantDbContext : DbContext
    {
        public TenantDbContext(DbContextOptions<TenantDbContext> options) : base(options) { }

        public DbSet<Order> Orders { get; set; } = default!;
    }
}
