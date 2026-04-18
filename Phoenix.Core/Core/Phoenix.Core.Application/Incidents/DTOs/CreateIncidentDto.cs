namespace Phoenix.Core.Application.Incidents.DTOs;

public record CreateIncidentDto(
    string Title,
    string Description,
    Guid SeverityId,
    Guid ReporterId,
    Guid? AssigneeId,
    Guid AffectedUnitId,
    Guid RootCauseUnitId
);