using DemoGenerators.Shared.Attributes;

namespace DemoGenerators.Api;

public static partial class ServiceCollectionExtensions
{
    public static IServiceCollection AddDecorated(this IServiceCollection services)
    {
        AddGeneratedDecorators(services);
        return services;
    }
    
    [DecoratorRegistration]
    static partial void AddGeneratedDecorators(IServiceCollection services);
    // {
    //     services.Decorate<IDbSession, SessionDecorated>();
    // }
}