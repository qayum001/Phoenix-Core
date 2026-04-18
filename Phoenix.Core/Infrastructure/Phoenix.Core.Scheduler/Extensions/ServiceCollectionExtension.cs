using Microsoft.Extensions.DependencyInjection;
using Phoenix.Core.Scheduler.Scheduler;
using Quartz;

namespace Phoenix.Core.Scheduler.Extensions;

public static class ServiceCollectionExtension
{
    public static void AddScheduler(this IServiceCollection services)
    {
        services.AddQuartz();
        
        services.ConfigureOptions<BackgroundJobSetup>();
        
        services.AddQuartzHostedService(options =>
        {
            options.WaitForJobsToComplete = true;
        });
    }
}