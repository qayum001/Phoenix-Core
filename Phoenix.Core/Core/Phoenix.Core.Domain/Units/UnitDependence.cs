using Phoenix.Core.Domain.Abstractions;

namespace Phoenix.Core.Domain.Units;

public class UnitDependence : KeylessEntity
{
    public Guid DependedUnitId { get; init; }
    // тот что сверху зависит от того что снизу
    public Guid DependsOnUnitId { get; init; }
    public UnitDependencyType UnitDependencyType { get; set; }

    public UnitDependence(Guid dependedId, Guid dependsOnId, UnitDependencyType type)
    {
        if (dependedId == dependsOnId)
            throw new ArgumentException("Unit cannot depend on itself");
        
        DependedUnitId = dependedId;
        DependsOnUnitId = dependsOnId;
        UnitDependencyType = type;
    }
    
    private UnitDependence() { }
}

public enum UnitDependencyType
{
    Hard,
    Soft,
    Fallback
}