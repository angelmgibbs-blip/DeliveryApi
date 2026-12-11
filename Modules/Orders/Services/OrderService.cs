using DeliveryApi.Exceptions;
using DeliveryApi.Modules.Orders.Dtos;
using DeliveryApi.Modules.Orders.Entities;
using DeliveryApi.Modules.Orders.Repositories;

namespace DeliveryApi.Modules.Orders.Services;

public class OrderService(IOrderRepository repository) : IOrderService
{
    public async Task<List<OrderResponseDto>> GetAllAsync()
    {
        var orders = await repository.GetAllAsync();
        return orders.Select(MapToResponse).ToList();
    }

    public async Task<OrderResponseDto> GetByIdAsync(int id)
    {
        var order = await repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Order with id {id} was not found.");

        return MapToResponse(order);
    }

    public async Task<OrderResponseDto> CreateAsync(OrderCreateDto dto)
    {
        var order = new Order
        {
            CustomerName = dto.CustomerName.Trim(),
            DeliveryAddress = dto.DeliveryAddress.Trim(),
            Status = "Pending",
            TotalAmount = dto.TotalAmount
        };

        var created = await repository.AddAsync(order);
        return MapToResponse(created);
    }

    public async Task<OrderResponseDto> PatchAsync(int id, OrderPatchDto dto)
    {
        var order = await repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Order with id {id} was not found.");

        if (dto.CustomerName is not null)
        {
            order.CustomerName = dto.CustomerName.Trim();
        }

        if (dto.DeliveryAddress is not null)
        {
            order.DeliveryAddress = dto.DeliveryAddress.Trim();
        }

        if (dto.Status is not null)
        {
            order.Status = dto.Status.Trim();
        }

        if (dto.TotalAmount is not null)
        {
            order.TotalAmount = dto.TotalAmount.Value;
        }

        await repository.SaveChangesAsync();
        return MapToResponse(order);
    }

    public async Task DeleteAsync(int id)
    {
        var order = await repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Order with id {id} was not found.");

        await repository.DeleteAsync(order);
    }

    private static OrderResponseDto MapToResponse(Order order) => new()
    {
        Id = order.Id,
        CustomerName = order.CustomerName,
        DeliveryAddress = order.DeliveryAddress,
        Status = order.Status,
        TotalAmount = order.TotalAmount
    };
}