using Microsoft.Extensions.DependencyInjection;

namespace SimpleLogisticsDemo.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<Services.IOrderService, Services.OrderService>();
        return services;
    }
}
