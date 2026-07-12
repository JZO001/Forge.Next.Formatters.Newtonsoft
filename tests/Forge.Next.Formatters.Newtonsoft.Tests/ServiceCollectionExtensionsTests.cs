using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Forge.Next.Formatters.Newtonsoft.Tests;

/// <summary>
/// Unit tests for <see cref="ServiceCollectionExtensions"/>. These verify the two registration entry
/// points, <see cref="ServiceCollectionExtensions.AddForgeNewtonsoftJsonFormatterAsScoped"/> and
/// <see cref="ServiceCollectionExtensions.AddForgeNewtonsoftJsonFormatterAsSingleton"/>: that each
/// registers the open-generic Newtonsoft formatter with the correct service type, implementation type
/// and lifetime, that the registration can be resolved from a built container, and that both methods
/// return the same collection (fluent API).
/// </summary>
public class ServiceCollectionExtensionsTests
{
    // ------------------------------------------------------------------
    // AddForgeNewtonsoftJsonFormatterAsScoped
    // ------------------------------------------------------------------

    /// <summary>
    /// The scoped extension must return the very same <see cref="IServiceCollection"/> instance it was
    /// given, so that registration calls can be chained fluently.
    /// </summary>
    [Fact]
    public void AddForgeNewtonsoftJsonFormatterAsScoped_ReturnsSameServiceCollection_Test()
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();

        // Act
        IServiceCollection returned = services.AddForgeNewtonsoftJsonFormatterAsScoped();

        // Assert: identical reference.
        Assert.Same(services, returned);
    }

    /// <summary>
    /// The scoped method must register the open-generic formatter exactly once, mapping
    /// <see cref="INewtonsoftJsonFormatter{T}"/> to <see cref="NewtonsoftJsonFormatter{T}"/> with a
    /// scoped lifetime.
    /// </summary>
    [Fact]
    public void AddForgeNewtonsoftJsonFormatterAsScoped_RegistersOpenGenericAsScoped_Test()
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();

        // Act
        services.AddForgeNewtonsoftJsonFormatterAsScoped();

        // Assert: exactly one descriptor with matching details.
        ServiceDescriptor descriptor = Assert.Single(
            services, d => d.ServiceType == typeof(INewtonsoftJsonFormatter<>));

        Assert.Equal(typeof(NewtonsoftJsonFormatter<>), descriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
    }

    /// <summary>
    /// The scoped registration must be resolvable from a fully built container, within a scope, and
    /// produce the concrete implementation type.
    /// </summary>
    [Fact]
    public void AddForgeNewtonsoftJsonFormatterAsScoped_RegistrationCanBeResolved_Test()
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();
        services.AddForgeNewtonsoftJsonFormatterAsScoped();
        using ServiceProvider provider = services.BuildServiceProvider();

        // Act: resolve within a scope (the registration is scoped).
        using IServiceScope scope = provider.CreateScope();

        // Assert
        Assert.IsType<NewtonsoftJsonFormatter<string>>(
            scope.ServiceProvider.GetRequiredService<INewtonsoftJsonFormatter<string>>());
    }

    // ------------------------------------------------------------------
    // AddForgeNewtonsoftJsonFormatterAsSingleton
    // ------------------------------------------------------------------

    /// <summary>
    /// The singleton extension must also return the same collection instance for fluent chaining.
    /// </summary>
    [Fact]
    public void AddForgeNewtonsoftJsonFormatterAsSingleton_ReturnsSameServiceCollection_Test()
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();

        // Act
        IServiceCollection returned = services.AddForgeNewtonsoftJsonFormatterAsSingleton();

        // Assert
        Assert.Same(services, returned);
    }

    /// <summary>
    /// The singleton method must register the open-generic formatter exactly once with a singleton
    /// lifetime and the correct implementation type.
    /// </summary>
    [Fact]
    public void AddForgeNewtonsoftJsonFormatterAsSingleton_RegistersOpenGenericAsSingleton_Test()
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();

        // Act
        services.AddForgeNewtonsoftJsonFormatterAsSingleton();

        // Assert
        ServiceDescriptor descriptor = Assert.Single(
            services, d => d.ServiceType == typeof(INewtonsoftJsonFormatter<>));

        Assert.Equal(typeof(NewtonsoftJsonFormatter<>), descriptor.ImplementationType);
        Assert.Equal(ServiceLifetime.Singleton, descriptor.Lifetime);
    }

    /// <summary>
    /// The singleton registration must be resolvable from a built container and produce the concrete
    /// implementation type; the same instance is returned across scopes.
    /// </summary>
    [Fact]
    public void AddForgeNewtonsoftJsonFormatterAsSingleton_RegistrationCanBeResolved_Test()
    {
        // Arrange
        IServiceCollection services = new ServiceCollection();
        services.AddForgeNewtonsoftJsonFormatterAsSingleton();
        using ServiceProvider provider = services.BuildServiceProvider();

        // Act
        INewtonsoftJsonFormatter<string> first = provider.GetRequiredService<INewtonsoftJsonFormatter<string>>();
        INewtonsoftJsonFormatter<string> second = provider.GetRequiredService<INewtonsoftJsonFormatter<string>>();

        // Assert: concrete type and singleton semantics.
        Assert.IsType<NewtonsoftJsonFormatter<string>>(first);
        Assert.Same(first, second);
    }
}
