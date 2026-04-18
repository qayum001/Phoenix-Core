using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Common.Exceptions;
using Phoenix.Core.Application.Incidents.DTOs;
using Phoenix.Core.Application.Users.Exceptions;
using Phoenix.Core.Domain.Incidents;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Application.Incidents.Commands;

public record CreateIncidentCommand(CreateIncidentDto Dto) : IRequest<Guid>;

internal class CreateIncidentCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateIncidentCommand, Guid>
{
    public async Task<Guid> Handle(CreateIncidentCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;

        var reporter = await context.Users
            .FirstOrDefaultAsync(e => e.Id == dto.ReporterId, cancellationToken);
        if (reporter is null)
            throw new UserNotFoundException("Reported user is not found");

        User? assignee = null;
        if (dto.AssigneeId is not null)
            assignee = await context.Users.FirstOrDefaultAsync(e => e.Id == dto.AssigneeId.Value, cancellationToken);
        
        var severity = await context.IncidentSeverities.FirstOrDefaultAsync(e => e.Id == dto.SeverityId, cancellationToken);
        if (severity is null)
            throw new NotFoundException("Severity is not found while creating incident");
        
        var affectedUnit = await context.Units.FirstOrDefaultAsync(e => e.Id == dto.AffectedUnitId, cancellationToken);
        if (affectedUnit is null)
            throw new NotFoundException("Affected unit is not found while creating incident");
        
        var rootCauseUnit = await context.Units.FirstOrDefaultAsync(e => e.Id == dto.RootCauseUnitId, cancellationToken);
        if (rootCauseUnit is null)
            throw new NotFoundException("Root Cause unit is not found while creating incident");
        
        // Question: чекни IncidentStatus, какой статус надо при создании?
        // или вообще надо в запросе передавать начальный статус?
        var incident = Incident.Create(dto.Title, dto.Description, IncidentStatus.Open, severity, reporter, assignee, affectedUnit, rootCauseUnit);
        
        await context.Incidents.AddAsync(incident, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        
        return incident.Id;
    }
}
