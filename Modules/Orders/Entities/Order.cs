using DeliveryApi.Modules.Customers.Entities;

namespace DeliveryApi.Modules.Orders.Entities;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
}