using DeliveryApi.Modules.Orders.Entities;

namespace DeliveryApi.Modules.Customers.Entities;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public ICollection<Order> Orders { get; set; } = [];
}