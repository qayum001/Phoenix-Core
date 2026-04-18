using Phoenix.Core.Domain.Abstractions;
using Phoenix.Core.Domain.Common.Values;

namespace Phoenix.Core.Domain.Incidents;

public class IncidentImpactType : BaseEntity
{
    public TextValue Name { get; private set; }
    public TextValue Description { get; private set; }
    public Ratio Ratio { get; private set; }
    
    private IncidentImpactType(Guid id) : base(id) { }

    public IncidentImpactType(Guid id, string name, string description, double ratio) : base(id)
    {
        Name = new(name);
        Description = new(description);
        Ratio = new Ratio(ratio);
    }
}