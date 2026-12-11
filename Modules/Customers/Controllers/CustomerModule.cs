using DeliveryApi.Modules.Customers.Repositories;
using DeliveryApi.Modules.Customers.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DeliveryApi.Modules.Customers;

public static class CustomerModule
{
    public static IServiceCollection AddCustomerModule(this IServiceCollection services)
    {
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<ICustomerService, CustomerService>();

        return services;
    }
}