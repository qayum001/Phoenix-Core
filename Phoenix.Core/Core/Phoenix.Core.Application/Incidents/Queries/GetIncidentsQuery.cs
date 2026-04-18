using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Incidents.DTOs;

namespace Phoenix.Core.Application.Incidents.Queries;

public record GetIncidentsQuery : IRequest<List<IncidentDto>>;

internal class GetIncidentsQueryHandler(IApplicationDbContext context) : IRequestHandler<GetIncidentsQuery, List<IncidentDto>>
{
    public async Task<List<IncidentDto>> Handle(GetIncidentsQuery request, CancellationToken cancellationToken)
    {
        var incidents = await context.Incidents
            .Include(e => e.Assignee)
            .Include(e => e.Reporter)
            .Include(e => e.AffectedUnit)
            .Include(e => e.ErrorEmitter)
            .Include(e => e.Severity)
            .ToListAsync(cancellationToken);

        return incidents.Select(i => new IncidentDto(i)).ToList();
    }
}
