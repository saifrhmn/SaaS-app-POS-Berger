using Microsoft.EntityFrameworkCore;
using SaaSApp.API.Models;

namespace SaaSApp.API.Data
{
    public class MasterDbContext : DbContext
    {
        public MasterDbContext(DbContextOptions<MasterDbContext> options) : base(options) { }

        public DbSet<Tenant> Tenants { get; set; } = default!;
    }
}
