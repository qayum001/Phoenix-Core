using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Phoenix.Core.Application.Extensions;

public static class ServiceProviderExtension
{
    public static void AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(e =>
        {
            e.RegisterServicesFromAssembly(Assembly.GetAssembly(typeof(ServiceProviderExtension))!);
        });
    }
}