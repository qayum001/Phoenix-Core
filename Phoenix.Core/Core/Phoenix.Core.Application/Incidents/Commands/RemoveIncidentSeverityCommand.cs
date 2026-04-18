using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Common.Exceptions;

namespace Phoenix.Core.Application.Incidents.Commands;

public record RemoveIncidentSeverityCommand(Guid Id) : IRequest;

internal class RemoveIncidentSeverityCommandHandler(IApplicationDbContext context) : IRequestHandler<RemoveIncidentSeverityCommand>
{
    public async Task Handle(RemoveIncidentSeverityCommand request, CancellationToken cancellationToken)
    {
        var severity = await context.IncidentSeverities.FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);
        if (severity is null)
            throw new NotFoundException("No Incident severity found to remove");
        
        context.IncidentSeverities.Remove(severity);
        await context.SaveChangesAsync(cancellationToken);
    }
}
