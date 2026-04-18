using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Persistence.Context;

namespace Phoenix.Core.Persistence.Extensions;

public static class ServiceProviderExtension
{
    public static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>((provider, options) =>
        {
            var mediator = provider.GetService<IMediator>();
            var logger = provider.GetRequiredService<ILogger<TransactionInterceptor>>();

            if (mediator != null)
                options.AddInterceptors(new TransactionInterceptor(mediator, logger));
        }).AddNpgsql<ApplicationDbContext>(configuration["ConnectionStrings:Postgres"]);
        
        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
    }
}