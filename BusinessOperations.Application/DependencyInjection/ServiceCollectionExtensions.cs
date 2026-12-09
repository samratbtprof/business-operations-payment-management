using Microsoft.Extensions.DependencyInjection;

namespace BusinessOperations.Application.DependencyInjection;

/// <summary>
/// Provides extension methods for registering application-layer services
/// and their dependencies with the dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Application service registrations will be added here.

        return services;
    }
}