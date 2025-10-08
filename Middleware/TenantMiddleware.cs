using Microsoft.AspNetCore.Http;
using SaaSApp.API.Services;

namespace SaaSApp.API.Middleware
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, TenantService tenantService)
        {
            // Tenant identifier header
            var tenantHeader = context.Request.Headers["X-Tenant"].ToString();
            if (string.IsNullOrWhiteSpace(tenantHeader))
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsync("Tenant header missing. Add header 'X-Tenant'.");
                return;
            }

            try
            {
                var conn = tenantService.GetTenantConnection(tenantHeader);
                // Store the tenant connection in HttpContext.Items for controllers to use
                context.Items["TenantConnection"] = conn;
            }
            catch (KeyNotFoundException ex)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsync(ex.Message);
                return;
            }

            await _next(context);
        }
    }
}
