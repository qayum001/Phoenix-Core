using Phoenix.Core.Domain.Abstractions;
using Phoenix.Core.Domain.Common.Values;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Domain.Units;

public class Unit : BaseEntity // done
{
    private readonly List<Unit> _subUnits = [];
    private readonly List<Team> _teams = [];
    private readonly List<UnitMetric> _metrics = [];
    private readonly List<UnitDependence> _dependencies = [];
    
    public TextValue Name { get; private set; }
    public TextValue Description { get; private set; }
    public UnitSeverity Severity { get; private set; }
    public IReadOnlyCollection<Unit> SubUnits => _subUnits;
    public Unit? ParentUnit { get; private set; }
    public UnitConsumerType UnitConsumerType { get; private set; }
    public UnitType UnitType { get; private set; }
    public IReadOnlyCollection<Team> Teams => _teams;
    public IReadOnlyCollection<UnitMetric> Metrics => _metrics;
    public IReadOnlyCollection<UnitDependence> Dependencies => _dependencies;
    
    private Unit(Guid id) : base(id) { }
    private Unit(Guid id, string name, string description, UnitSeverity severity, UnitConsumerType consumerType,
        UnitType unitType, Unit? parentUnit, List<UnitDependence> dependencies) : base(id)
    {
        Name = new(name);
        Description = new(description);
        Severity = severity;
        UnitConsumerType = consumerType;
        UnitType = unitType;
        ParentUnit = parentUnit;
        
        _dependencies.AddRange(dependencies);
    }

    public static Unit Create(Guid id, string name, string description, UnitSeverity severity, UnitConsumerType consumerType,
        UnitType unitType, Unit? parent, List<UnitDependence> dependencies)
    {
        return new(id, name, description, severity, consumerType, unitType, parent, dependencies);
    }

    public void UpdateName(string name)
    {
        if (name != Name.Value)
            Name = new(name);
    }
    
    public void UpdateSeverity(UnitSeverity severity)
    {
        if (Severity.Equals(severity))
            return;
            
        Severity = severity;
        // TODO: Add event
    }
    
    public void AddSubUnit(Unit subUnit)
    {
        if (_subUnits.Contains(subUnit) && subUnit.Id != Id)
            return;
        
        _subUnits.Add(subUnit);
        subUnit.ParentUnit = this;
    }

    public void RemoveSubUnit(Unit subUnitId)
    {
        _subUnits.Remove(subUnitId);
    }
    
    public void AddTeam(Team team)
    {
        if (_teams.Contains(team))
            return;
        
        _teams.Add(team);
    }

    public void RemoveTeam(Team team)
    {
        _teams.Remove(team);
    }
    
    public void AddMetric(UnitMetric metric)
    {
        if (_metrics.Any(e => e.Id == metric.Id))
            return;
        
        _metrics.Add(metric);
    }

    public void RemoveMetric(UnitMetric metric)
    {
        _metrics.Remove(metric);
    }
}

public enum UnitConsumerType
{
    Customer,
    Employee,
}

public enum UnitType
{
    Technical,
    Business,
}