using Microsoft.Extensions.DependencyInjection;
using TriboRev.Application.UseCases;

namespace TriboRev.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IDispatchAlertUseCase, DispatchAlertUseCase>();
        return services;
    }
}
