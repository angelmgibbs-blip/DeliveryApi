using System.ComponentModel.DataAnnotations;

namespace DeliveryApi.Modules.Orders.Dtos;

public class OrderCreateDto
{
    [Required(ErrorMessage = "El ID del cliente es requerido")]
    [Range(1, int.MaxValue, ErrorMessage = "El ID del cliente debe ser mayor a 0")]
    public int CustomerId { get; set; }

    [Range(0.01, 99999999.99, ErrorMessage = "El monto total debe ser mayor a 0")]
    public decimal TotalAmount { get; set; }
}