using Phoenix.Core.Domain.Abstractions;
using Phoenix.Core.Domain.Common.Values;

namespace Phoenix.Core.Domain.Units;

public class UnitSeverity : BaseEntity
{
    public TextValue Name { get; private set; }
    public TextValue Description { get; private set; }
    public PositiveNumber Coefficient { get; private set; }
    
    private UnitSeverity(Guid id) : base(id) { }

    public UnitSeverity(Guid id, string name, string description, double coefficient) : base(id)
    {
        Name = new (name);
        Description = new (description);
        Coefficient = new (coefficient);
    }
}