using DeliveryApi.Data;
using DeliveryApi.Modules.Customers.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeliveryApi.Modules.Customers.Repositories;

public class CustomerRepository(AppDbContext context) : ICustomerRepository
{
    public async Task<List<Customer>> GetAllAsync()
    {
        return await context.Customers
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await context.Customers.FindAsync(id);
    }

    public async Task<Customer> AddAsync(Customer customer)
    {
        context.Customers.Add(customer);
        await context.SaveChangesAsync();
        return customer;
    }

    public async Task DeleteAsync(Customer customer)
    {
        context.Customers.Remove(customer);
        await context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}