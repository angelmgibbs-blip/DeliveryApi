using DeliveryApi.Modules.Orders.Repositories;
using DeliveryApi.Modules.Orders.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DeliveryApi.Modules.Orders;

public static class OrderModule
{
    public static IServiceCollection AddOrderModule(this IServiceCollection services)
    {
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderService, OrderService>();
        return services;
    }
}