using Phoenix.Core.Domain.Incidents;

namespace Phoenix.Core.Application.Incidents.DTOs;

public class IncidentSeverityDto(IncidentSeverity severity)
{
    public Guid Id { get; } = severity.Id;
    public string Name { get; } = severity.Name.Value;
    public string Description { get; } = severity.Description.Value;
    public double Coefficient { get; } = severity.Coefficient.Value;
}