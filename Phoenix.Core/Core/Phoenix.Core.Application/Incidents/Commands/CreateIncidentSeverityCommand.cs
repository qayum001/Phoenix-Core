using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Common.Exceptions;
using Phoenix.Core.Domain.Incidents;

namespace Phoenix.Core.Application.Incidents.Commands;

public record CreateIncidentSeverityCommand(string Name, string Description, double Coefficient) : IRequest<IncidentSeverity>;

internal class CreateIncidentSeverityCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateIncidentSeverityCommand, IncidentSeverity>
{
    public async Task<IncidentSeverity> Handle(CreateIncidentSeverityCommand command, CancellationToken cancellationToken)
    {
        var id = Guid.NewGuid();
        var severity = new IncidentSeverity(id, command.Name, command.Description, command.Coefficient);
        
        var allNames = await context.IncidentSeverities
            .Select(e => e.Name.Value).ToListAsync(cancellationToken);

        if (allNames.Contains(command.Name))
            throw new AlreadyExistsException("Incident severity with this name already exists");

        await context.IncidentSeverities.AddAsync(severity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return severity;
    }
}