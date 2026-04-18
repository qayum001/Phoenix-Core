using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Common.Exceptions;
using Phoenix.Core.Domain.Incidents;

namespace Phoenix.Core.Application.Incidents.Commands;

public record UpdateIncidentSeverityCoefficientCommand(Guid Id, double NewValue) : IRequest<IncidentSeverity>;

internal class UpdateIncidentSeverityCoefficientCommandHandler(IApplicationDbContext context) 
    : IRequestHandler<UpdateIncidentSeverityCoefficientCommand, IncidentSeverity>
{
    public async Task<IncidentSeverity> Handle(UpdateIncidentSeverityCoefficientCommand request, CancellationToken cancellationToken)
    {
        var severity = await context.IncidentSeverities.FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);
        if (severity is null)
            throw new NotFoundException("No incident severity found to update");
        
        severity.UpdateCoefficient(request.NewValue);
        await context.SaveChangesAsync(cancellationToken);
        
        return severity;
    }
}
