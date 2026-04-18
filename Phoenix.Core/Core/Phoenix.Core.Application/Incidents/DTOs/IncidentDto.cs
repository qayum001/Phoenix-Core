using Phoenix.Core.Application.Units.DTOs;
using Phoenix.Core.Application.Users.DTOs;
using Phoenix.Core.Domain.Incidents;

namespace Phoenix.Core.Application.Incidents.DTOs;
public class IncidentDto(Incident incident)
{
    public Guid Id { get; } = incident.Id;
    public string Title { get; } = incident.Title.Value;
    public string Description { get; } = incident.Description.Value;
    public IncidentStatus Status { get; } = incident.Status;
    public IncidentSeverityDto Severity { get; } = new (incident.Severity);
    public UserDto Reporter { get; } = new (incident.Reporter);
    public UserDto? Assignee { get; } = incident.Assignee is null ? null : new UserDto(incident.Assignee);
    public SmallUnitDto AffectedUnit { get; } = new (incident.AffectedUnit);
    public SmallUnitDto RootCauseUnit { get; } = new (incident.ErrorEmitter);
    public DateTime CreatedAt { get; } = incident.CreatedAt;
}
