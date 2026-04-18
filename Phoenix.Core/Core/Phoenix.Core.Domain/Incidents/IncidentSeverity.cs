using Phoenix.Core.Domain.Abstractions;
using Phoenix.Core.Domain.Common.Values;

namespace Phoenix.Core.Domain.Incidents;

public class IncidentSeverity : BaseEntity
{
    public TextValue Name { get; private set; }
    public TextValue Description { get; private set; }
    public PositiveNumber Coefficient { get; private set; }
    
    private IncidentSeverity(Guid id) : base(id) { }
    
    public IncidentSeverity(Guid id, string name, string description, double coefficient) : base(id)
    {
        Name = new (name);
        Description = new (description);
        Coefficient = new (coefficient);
    }

    public void UpdateCoefficient(double coefficient)
    {
        Coefficient = new (coefficient);
    }
}