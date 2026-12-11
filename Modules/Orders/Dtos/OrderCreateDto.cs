using System.ComponentModel.DataAnnotations;

namespace DeliveryApi.Modules.Orders.Dtos;

public class OrderCreateDto
{
    [Required(ErrorMessage = "El nombre del cliente es requerido")]
    [MaxLength(150, ErrorMessage = "El nombre no puede superar 150 caracteres")]
    public required string CustomerName { get; set; }

    [Required(ErrorMessage = "La dirección de entrega es requerida")]
    [MaxLength(250, ErrorMessage = "La dirección no puede superar 250 caracteres")]
    public required string DeliveryAddress { get; set; }

    [Range(0.01, 99999999.99, ErrorMessage = "El monto total debe ser mayor a 0")]
    public decimal TotalAmount { get; set; }
}