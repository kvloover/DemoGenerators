using DemoGenerators.Domain;
using DemoGenerators.Shared.Attributes;

namespace DemoGenerators.Api;

public static partial class ServiceCollectionExtensions
{
    // public static IServiceCollection AddServicesManually(this IServiceCollection services)
    //     => services.Decorate<IDbSession, SessionDecorated>();

    [DecoratorRegistration]
    public static partial IServiceCollection AddGeneratedDecorators(this IServiceCollection services);
}