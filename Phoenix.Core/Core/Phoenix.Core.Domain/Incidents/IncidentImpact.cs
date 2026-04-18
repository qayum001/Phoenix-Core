using Phoenix.Core.Domain.Abstractions;
using Phoenix.Core.Domain.Common.Values;
using Phoenix.Core.Domain.Incidents.Events;

namespace Phoenix.Core.Domain.Incidents;

public class IncidentImpact : BaseEntity // done
{
    private DateTime? _ended;
    
    public TextValue Title { get; private set; }
    public TextValue Description { get; private set; }
    public IncidentImpactType Type { get; private set; }
    public DateTime StartedAt { get; init; }
    public Guid IncidentId { get; init; }
    public Incident Incident { get; init; }
    
    public DateTime? EndedAt { 
        get => _ended;
        set
        {
            _ended = value;
            AddEvent(new IncidentImpactClosedEvent());
        } 
    }
    
    public bool IsEnded => _ended.HasValue;
    
    private IncidentImpact(Guid id) : base(id) { }

    public IncidentImpact(Guid id, Incident incident, IncidentImpactType type,
        string title, string description, DateTime started, DateTime? ended = null) : base(id)
    {
        Title = new(title);
        Description = new (description);
        Type = type;
        StartedAt = started;
        EndedAt = ended;
        Incident = incident;
        IncidentId = incident.Id;
    }
}