using Microsoft.Extensions.DependencyInjection;

namespace Forge.Next.Formatters.Newtonsoft;

/// <summary>
/// Extension methods for IServiceCollection to add the Newtonsoft.Json based Forge formatter.
/// </summary>
public static class ServiceCollectionExtensions
{

    /// <summary>
    /// Adds the Newtonsoft.Json formatter to the IServiceCollection for dependency injection with a scoped lifetime.
    /// </summary>
    /// <param name="services">The IServiceCollection to add the formatter to.</param>
    /// <returns>The IServiceCollection with the added formatter.</returns>
    public static IServiceCollection AddForgeNewtonsoftJsonFormatterAsScoped(this IServiceCollection services)
    {
        return services
            .AddScoped(typeof(INewtonsoftJsonFormatter<>), typeof(NewtonsoftJsonFormatter<>));
    }

    /// <summary>
    /// Adds the Newtonsoft.Json formatter to the IServiceCollection for dependency injection as a singleton.
    /// </summary>
    /// <param name="services">The IServiceCollection to add the formatter to.</param>
    /// <returns>The IServiceCollection with the added formatter.</returns>
    public static IServiceCollection AddForgeNewtonsoftJsonFormatterAsSingleton(this IServiceCollection services)
    {
        return services
            .AddSingleton(typeof(INewtonsoftJsonFormatter<>), typeof(NewtonsoftJsonFormatter<>));
    }

}
