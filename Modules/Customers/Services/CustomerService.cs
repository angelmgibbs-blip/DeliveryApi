using DeliveryApi.Exceptions;
using DeliveryApi.Modules.Customers.Dtos;
using DeliveryApi.Modules.Customers.Entities;
using DeliveryApi.Modules.Customers.Repositories;

namespace DeliveryApi.Modules.Customers.Services;

public class CustomerService(ICustomerRepository repository) : ICustomerService
{
    public async Task<List<CustomerResponseDto>> GetAllAsync()
    {
        var customers = await repository.GetAllAsync();
        return customers.Select(MapToResponse).ToList();
    }

    public async Task<CustomerResponseDto> GetByIdAsync(int id)
    {
        var customer = await repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Customer with id {id} was not found.");

        return MapToResponse(customer);
    }

    public async Task<CustomerResponseDto> CreateAsync(CustomerCreateDto dto)
    {
        var customer = new Customer
        {
            Name = dto.Name.Trim(),
            Phone = dto.Phone.Trim(),
            Address = dto.Address.Trim()
        };

        var created = await repository.AddAsync(customer);
        return MapToResponse(created);
    }

    public async Task<CustomerResponseDto> PatchAsync(int id, CustomerPatchDto dto)
    {
        var customer = await repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Customer with id {id} was not found.");

        if (dto.Name is not null)
        {
            customer.Name = dto.Name.Trim();
        }

        if (dto.Phone is not null)
        {
            customer.Phone = dto.Phone.Trim();
        }

        if (dto.Address is not null)
        {
            customer.Address = dto.Address.Trim();
        }

        await repository.SaveChangesAsync();
        return MapToResponse(customer);
    }

    public async Task DeleteAsync(int id)
    {
        var customer = await repository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Customer with id {id} was not found.");

        await repository.DeleteAsync(customer);
    }

    private static CustomerResponseDto MapToResponse(Customer customer) => new()
    {
        Id = customer.Id,
        Name = customer.Name,
        Phone = customer.Phone,
        Address = customer.Address
    };
}