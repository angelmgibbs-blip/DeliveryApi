using DeliveryApi.Modules.Orders.Dtos;

namespace DeliveryApi.Modules.Orders.Services;

public interface IOrderService
{
    Task<List<OrderResponseDto>> GetAllAsync();
    Task<OrderResponseDto> GetByIdAsync(int id);
    Task<OrderResponseDto> CreateAsync(OrderCreateDto dto);
    Task<OrderResponseDto> PatchAsync(int id, OrderPatchDto dto);
    Task DeleteAsync(int id);
}