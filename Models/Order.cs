namespace SaaSApp.API.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } = default!;
        public string CustomerName { get; set; } = default!;
        public decimal Amount { get; set; }
    }
}
