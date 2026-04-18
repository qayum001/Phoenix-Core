using Phoenix.Core.Domain.Incidents;

namespace Phoenix.Core.Application.Incidents.DTOs;

public class IncidentGroupDto(IncidentGroup incidentGroup)
{
    public Guid Id { get; init; } = incidentGroup.Id;
    public string Name { get; init; } = incidentGroup.Name.Value;
    public List<IncidentDto> Incidents { get; init; } = incidentGroup.Incidents.Select(x => new IncidentDto(x)).ToList();
    public IncidentDto? RootIncidentDto { get; init; } = incidentGroup.RootIncident is null ? null : new (incidentGroup.RootIncident);
    public IncidentSeverityDto MaxSeverityFactor { get; init; } = new (incidentGroup.MaxSeverity);
    public DateTime FirstOpenedIncidentDate { get; init; } = incidentGroup.FirstOpenedIncidentDate;
    public DateTime? LastClosedIncidentDate { get; init; } = incidentGroup.LastClosedIncidentDate;
    public TimeSpan GroupLiveTime = incidentGroup.GroupLiveTime;
}