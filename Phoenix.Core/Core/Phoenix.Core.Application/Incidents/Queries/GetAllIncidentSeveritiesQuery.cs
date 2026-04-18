using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Domain.Incidents;

namespace Phoenix.Core.Application.Incidents.Queries;

public record GetAllIncidentSeveritiesQuery : IRequest<List<IncidentSeverity>>;

internal class GetAllIncidentSeveritiesQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAllIncidentSeveritiesQuery, List<IncidentSeverity>>
{
    public async Task<List<IncidentSeverity>> Handle(GetAllIncidentSeveritiesQuery request, CancellationToken cancellationToken)
    {
        var severities = await context.IncidentSeverities.ToListAsync(cancellationToken: cancellationToken);
        return severities;
    }
}