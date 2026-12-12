using System.ComponentModel.DataAnnotations;

namespace DeliveryApi.Modules.Orders.Dtos;

public class OrderPatchDto
{
    [Range(1, int.MaxValue, ErrorMessage = "El ID del cliente debe ser mayor a 0")]
    public int? CustomerId { get; set; }

    [MaxLength(50, ErrorMessage = "El estado no puede superar 50 caracteres")]
    public string? Status { get; set; }

    [Range(0.01, 99999999.99, ErrorMessage = "El monto total debe ser mayor a 0")]
    public decimal? TotalAmount { get; set; }
}