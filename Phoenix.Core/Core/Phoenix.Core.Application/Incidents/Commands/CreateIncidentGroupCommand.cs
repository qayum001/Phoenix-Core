using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Incidents.DTOs;
using Phoenix.Core.Domain.Incidents;

namespace Phoenix.Core.Application.Incidents.Commands;

public record CreateIncidentGroupCommand(CreateIncidentGroupDto Dto) : IRequest<IncidentGroupDto>;

internal class CreateIncidentGroupCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateIncidentGroupCommand, IncidentGroupDto>
{
    public async Task<IncidentGroupDto> Handle(CreateIncidentGroupCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        
        var incidentGroupId = Guid.NewGuid();

        var incidents = await context.Incidents
            .Where(e => dto.IncidentsIds.Contains(e.Id))
            .ToListAsync(cancellationToken); 
        
        var rootIncident = await context.Incidents
            .FirstOrDefaultAsync(e => e.Id == dto.RootIncidentId, cancellationToken);
        
        var incidentGroup = new IncidentGroup(incidentGroupId, dto.Name, incidents, rootIncident, IncidentGroupStatus.Open);
        
        context.IncidentGroups.Add(incidentGroup);
        await context.SaveChangesAsync(cancellationToken);
        
        return new IncidentGroupDto(incidentGroup);
    }
}