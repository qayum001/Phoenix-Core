using Phoenix.Core.Domain.Incidents;

namespace Phoenix.Core.MessageBroker.Messages;

public class IncidentMessage(Incident incident)
{
    public Guid Id { get; } = incident.Id;
    public string Title { get; } = incident.Title.Value;
    public string Description { get; } = incident.Description.Value;
    public IncidentStatus Status { get; } = incident.Status;
    public double Severity { get; } = incident.Severity.Coefficient.Value; // TODO: тут надо отдельное дто. Суть передать и остальные поля Severity
    //public double InfluenceLevel { get; } = incident.InfluenceLevel;
    public Guid ReporterId { get; } = incident.Reporter.Id;
    public Guid AssigneeId { get; } = incident.Assignee?.Id ?? Guid.Empty;
    public Guid AffectedUnitId { get; } = incident.AffectedUnit.Id;
    public Guid RootCauseUnitId { get; } = incident.ErrorEmitter.Id;
    public DateTime CreatedAt { get; } = incident.CreatedAt;
}