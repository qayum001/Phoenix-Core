using Phoenix.Core.Domain.Abstractions;
using Phoenix.Core.Domain.Common.Values;

namespace Phoenix.Core.Domain.Incidents;

public class IncidentGroup : BaseEntity // done
{
    private readonly List<Incident> _incidents = [ ];
    
    public TextValue Name { get; private set; }
    public IReadOnlyCollection<Incident> Incidents => _incidents; 
    public Incident? RootIncident { get; private set; }
    // TODO: надо?
    //public double MaxInfluenceFactor { get; private set; }
    public IncidentSeverity MaxSeverity { get; private set; }
    public DateTime FirstOpenedIncidentDate { get; private set; }
    public DateTime? LastClosedIncidentDate { get; private set; }
    public TimeSpan GroupLiveTime { get; private set; }
    public IncidentGroupStatus Status { get; set; }
    
    private IncidentGroup(Guid id) : base(id) { }

    public IncidentGroup(Guid id, string name, List<Incident> incidents, Incident? rootIncident, IncidentGroupStatus status) : base(id)
    {
        if (incidents.Count == 0)
            throw new InvalidDataException("Cannot create group without incidents");

        var startDate = incidents.MinBy(e => e.OpenedAt)!.OpenedAt;
        var endDate = incidents.MaxBy(e => e.ClosedAt)?.ClosedAt;

        Name = new(name);
        _incidents.AddRange(incidents);
        RootIncident = rootIncident;
        MaxSeverity = incidents.MaxBy(e => e.Severity.Coefficient.Value)!.Severity;
        FirstOpenedIncidentDate = startDate;
        LastClosedIncidentDate = endDate;
        Status = status;
        
        if (endDate != null)
            GroupLiveTime = (TimeSpan)(endDate - startDate);
    }
}

public enum IncidentGroupStatus
{
    Open,
    Localized,
    Resolved,
    Canceled,
}