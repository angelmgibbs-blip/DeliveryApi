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
        var exists = await repository.CustomerExistsAsync(dto.CustomerId);
        if (!exists)
        {
            throw new NotFoundException($"Customer with id {dto.CustomerId} was not found.");
        }

        var order = new Order
        {
            CustomerId = dto.CustomerId,
            Status = "Pending",
            TotalAmount = dto.TotalAmount
        };

        var created = await repository.AddAsync(order);
        var loaded = await repository.GetByIdAsync(created.Id) ?? created;
        return MapToResponse(loaded);
    }

    public async Task<OrderResponseDto> PatchAsync(int id, OrderPatchDto dto)
    {
        var order = await repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Order with id {id} was not found.");

        if (dto.CustomerId is not null)
        {
            var exists = await repository.CustomerExistsAsync(dto.CustomerId.Value);
            if (!exists)
            {
                throw new NotFoundException($"Customer with id {dto.CustomerId.Value} was not found.");
            }
            order.CustomerId = dto.CustomerId.Value;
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
        var updated = await repository.GetByIdAsync(order.Id) ?? order;
        return MapToResponse(updated);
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
        CustomerId = order.CustomerId,
        CustomerName = order.Customer?.Name ?? string.Empty,
        DeliveryAddress = order.Customer?.Address ?? string.Empty,
        Status = order.Status,
        TotalAmount = order.TotalAmount
    };
}