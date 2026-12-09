using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BusinessOperations.Infrastructure.DependencyInjection;

/// <summary>
/// Provides extension methods for registering infrastructure services
/// and their dependencies with the dependency injection container.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Infrastructure service registrations will be added here.

        return services;
    }
}