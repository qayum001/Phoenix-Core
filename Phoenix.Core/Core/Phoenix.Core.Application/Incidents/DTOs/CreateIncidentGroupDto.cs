namespace Phoenix.Core.Application.Incidents.DTOs;

public record CreateIncidentGroupDto(
    string Name,
    List<Guid> IncidentsIds,
    Guid? RootIncidentId
);