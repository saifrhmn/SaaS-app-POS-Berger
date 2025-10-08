using Microsoft.AspNetCore.Mvc;
using SaaSApp.API.Data;
using SaaSApp.API.Models;
using SaaSApp.API.Services;

namespace SaaSApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly DbContextFactory _contextFactory;

        public OrdersController(DbContextFactory contextFactory)
        {
            _contextFactory = contextFactory;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var conn = HttpContext.Items["TenantConnection"]?.ToString();
            if (string.IsNullOrEmpty(conn)) return BadRequest("Tenant not found.");

            using var db = _contextFactory.CreateTenantDbContext(conn);
            var orders = db.Orders.ToList();
            return Ok(orders);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Order order)
        {
            var conn = HttpContext.Items["TenantConnection"]?.ToString();
            if (string.IsNullOrEmpty(conn)) return BadRequest("Tenant not found.");

            using var db = _contextFactory.CreateTenantDbContext(conn);
            db.Orders.Add(order);
            db.SaveChanges();
            return CreatedAtAction(nameof(Get), new { id = order.Id }, order);
        }
    }
}
