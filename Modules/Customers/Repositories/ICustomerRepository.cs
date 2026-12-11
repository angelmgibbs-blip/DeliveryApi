using DeliveryApi.Modules.Customers.Entities;

namespace DeliveryApi.Modules.Customers.Repositories;

public interface ICustomerRepository
{
    Task<List<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(int id);
    Task<Customer> AddAsync(Customer customer);
    Task DeleteAsync(Customer customer);
    Task SaveChangesAsync();
}