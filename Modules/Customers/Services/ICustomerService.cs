using DeliveryApi.Modules.Customers.Dtos;

namespace DeliveryApi.Modules.Customers.Services;

public interface ICustomerService
{
    Task<List<CustomerResponseDto>> GetAllAsync();
    Task<CustomerResponseDto> GetByIdAsync(int id);
    Task<CustomerResponseDto> CreateAsync(CustomerCreateDto dto);
    Task<CustomerResponseDto> PatchAsync(int id, CustomerPatchDto dto);
    Task DeleteAsync(int id);
}
