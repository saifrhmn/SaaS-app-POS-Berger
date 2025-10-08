# SaaSApp Sample (Separate Database Per Tenant)

## What this sample contains
- A `MasterDbContext` (MasterTenantDB) which stores `Tenants` and their connection strings.
- A per-tenant `TenantDbContext` which stores tenant-specific data (example: Orders).
- Middleware that reads `X-Tenant` header and sets the tenant connection string.
- A controller (`OrdersController`) showing how to use the tenant DB.

## How to use
1. Edit `appsettings.json` to set your `MasterConnection` connection string.
2. Create the Master database and add tenants:
   - Create a `Tenants` table in the master database.
   - Insert one or more rows with a `ConnectionString` pointing to each tenant database.
3. Create a tenant database for each tenant with the `Orders` table.
4. Run the project (dotnet run) and call endpoints with header `X-Tenant: TenantName`.

## Notes
- This is a minimal sample for educational purposes. In production:
  - Securely store connection strings (Azure Key Vault, AWS Secrets Manager, etc).
  - Handle migrations and seeding per-tenant.
  - Add caching, resilience and proper logging.
