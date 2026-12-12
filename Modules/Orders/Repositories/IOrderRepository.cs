using DeliveryApi.Modules.Orders.Entities;

namespace DeliveryApi.Modules.Orders.Repositories;

public interface IOrderRepository
{
    Task<List<Order>> GetAllAsync();
    Task<Order?> GetByIdAsync(int id);
    Task<bool> CustomerExistsAsync(int customerId);
    Task<Order> AddAsync(Order order);
    Task DeleteAsync(Order order);
    Task SaveChangesAsync();
}