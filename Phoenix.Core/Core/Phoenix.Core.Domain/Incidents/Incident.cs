using Phoenix.Core.Domain.Abstractions;
using Phoenix.Core.Domain.Common.Values;
using Phoenix.Core.Domain.Incidents.Events;
using Phoenix.Core.Domain.Units;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Domain.Incidents;

public class Incident : BaseEntity
{
    private readonly List<IncidentImpact> _incidentsImpacts = [ ];
    
    public TextValue Title { get; private set; }
    public TextValue Description { get; private set; }
    public IncidentStatus Status { get; private set; }
    public IncidentSeverity Severity { get; private set; }
    public User Reporter { get; private set; }
    public User? Assignee { get; private set; }
    public Unit AffectedUnit { get; private set; }
    public Unit ErrorEmitter { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime OpenedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; }
    public IReadOnlyList<IncidentImpact> IncidentImpacts => _incidentsImpacts;
    
    private Incident(Guid id) : base(id) { }

    public static Incident Create(string title, string description, IncidentStatus status, IncidentSeverity severity,
        User reporter, User? assignee, Unit affectedUnit, Unit rootCauseUnit)
    {
        var incident = new Incident(Guid.NewGuid())
        {
            Title = new (title),
            Description = new(description),
            Status = status,
            Severity = severity,
            Reporter = reporter,
            Assignee = assignee,
            AffectedUnit = affectedUnit,
            ErrorEmitter = rootCauseUnit,
            CreatedAt = DateTime.UtcNow,
            OpenedAt = DateTime.UtcNow,
            ClosedAt = null
        };
        
        incident.AddEvent(new IncidentCreatedDomainEvent(incident));
        
        return incident;
    }

    public void CloseIncident()
    {
        if (ClosedAt is not null)
            throw new InvalidOperationException("Cannot close Incident when the incident is already closed");
        
        ClosedAt = DateTime.UtcNow;
        AddEvent(new IncidentClosedDomainEvent(this));
    }

    public void AddImpact(IncidentImpact impact)
    {
        _incidentsImpacts.Add(impact);
        //TODO: Add event
    }
}

public enum IncidentStatus
{
    Pending,
    Open,
    Resolved,
    Cancelled,
}