using Microsoft.Extensions.DependencyInjection;
using Phoenix.Core.Application.Common.Services;

namespace Phoenix.Core.MessageBroker.Extensions;

public static class ServiceProviderExtension
{
    public static void AddMessageBroker(this IServiceCollection services)
    {
        services.AddSingleton<IMessageProducer, MessageProducer>();
        services.AddSingleton<MessageMapper>();
    }
}