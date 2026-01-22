using Microsoft.Extensions.DependencyInjection;
using SimpleLogisticsDemo.Domain.Interfaces;
using SimpleLogisticsDemo.Infrastructure.Repositories;

namespace SimpleLogisticsDemo.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
        return services;
    }
}
