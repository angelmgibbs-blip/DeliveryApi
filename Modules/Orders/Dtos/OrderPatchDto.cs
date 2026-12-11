namespace DeliveryApi.Modules.Orders.Dtos;

public class OrderPatchDto
{
    public string? CustomerName { get; set; }
    public string? DeliveryAddress { get; set; }
    public string? Status { get; set; }
    public decimal? TotalAmount { get; set; }
}