using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Incidents.DTOs;
using Phoenix.Core.Application.Incidents.Exceptions;

namespace Phoenix.Core.Application.Incidents.Queries;

public record GetIncidentQuery(Guid Id) : IRequest<IncidentDto>;

internal class GetIncidentQueryHandler(IApplicationDbContext context) : IRequestHandler<GetIncidentQuery, IncidentDto>
{
    public async Task<IncidentDto> Handle(GetIncidentQuery request, CancellationToken cancellationToken)
    {
        var incident = await context.Incidents
            .Include(e => e.Assignee)
            .Include(e => e.Reporter)
            .Include(e => e.AffectedUnit)
            .Include(e => e.ErrorEmitter)
            .Include(e => e.Severity)
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);
        
        if (incident is null) throw new IncidentNotFoundException();
        
        return new(incident);
    }
}
