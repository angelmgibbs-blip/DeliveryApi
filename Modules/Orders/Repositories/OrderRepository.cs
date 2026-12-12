using DeliveryApi.Data;
using DeliveryApi.Modules.Orders.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeliveryApi.Modules.Orders.Repositories;

public class OrderRepository(AppDbContext context) : IOrderRepository
{
    public async Task<List<Order>> GetAllAsync()
    {
        return await context.Orders
            .AsNoTracking()
            .Include(o => o.Customer)
            .ToListAsync();
    }

    public async Task<Order?> GetByIdAsync(int id)
    {
        return await context.Orders
            .Include(o => o.Customer)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async Task<bool> CustomerExistsAsync(int customerId)
    {
        return await context.Customers.AnyAsync(c => c.Id == customerId);
    }

    public async Task<Order> AddAsync(Order order)
    {
        context.Orders.Add(order);
        await context.SaveChangesAsync();
        return order;
    }

    public async Task DeleteAsync(Order order)
    {
        context.Orders.Remove(order);
        await context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}