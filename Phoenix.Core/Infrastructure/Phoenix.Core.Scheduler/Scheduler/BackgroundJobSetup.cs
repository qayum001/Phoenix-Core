using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Phoenix.Core.Scheduler.Jobs;
using Quartz;

namespace Phoenix.Core.Scheduler.Scheduler;

public class BackgroundJobSetup(IConfiguration configuration) : IConfigureOptions<QuartzOptions>
{
    public void Configure(QuartzOptions options)
    {
        var jobKey = new JobKey(nameof(GenerateShiftsJob));

        options.AddJob<GenerateShiftsJob>(opts => opts.WithIdentity(jobKey));
        
        var interval = int.Parse(configuration["Quartz:DutyAssignRateInSeconds"] ?? 
                                 throw new NullReferenceException("DutyAssignRateInSeconds not found or cannot be read"));

        options.AddTrigger(opts => opts
            .ForJob(jobKey).WithCalendarIntervalSchedule(e => e.WithIntervalInSeconds(interval)));
    }
}