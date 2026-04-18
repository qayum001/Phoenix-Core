using MediatR;
using Phoenix.Core.Application.Shifts.Commands;
using Quartz;

namespace Phoenix.Core.Scheduler.Jobs;

public class GenerateShiftsJob(IMediator mediator) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        await mediator.Send(new ComposeShiftForTeamCommand());
    }
}