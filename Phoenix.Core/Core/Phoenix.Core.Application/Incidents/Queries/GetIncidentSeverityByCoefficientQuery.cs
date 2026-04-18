using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Common.Exceptions;
using Phoenix.Core.Domain.Incidents;

namespace Phoenix.Core.Application.Incidents.Queries;

public record GetIncidentSeverityByCoefficientQuery(double Coefficient) : IRequest<IncidentSeverity>;

internal class GetIncidentSeverityByCoefficientQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetIncidentSeverityByCoefficientQuery, IncidentSeverity>
{
    public async Task<IncidentSeverity> Handle(GetIncidentSeverityByCoefficientQuery request, CancellationToken cancellationToken)
    {
        var severity = await context.IncidentSeverities
            .FirstOrDefaultAsync(e => e.Coefficient.Value == request.Coefficient, cancellationToken);

        if (severity is null)
            throw new NotFoundException("Incident severity is not found");

        return severity;
    }
}
