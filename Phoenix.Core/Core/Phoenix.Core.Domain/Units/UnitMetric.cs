using Phoenix.Core.Domain.Abstractions;

namespace Phoenix.Core.Domain.Units;

public class UnitMetric : BaseEntity
{
    public Guid UnitId { get; private set; }
    public Guid MetricId { get; private set; }
    public int InfluenceLevel { get; private set; }
    
    private UnitMetric(Guid id) : base(id) { }

    private UnitMetric(Guid id, Guid unitId, Guid metricId, int influenceLevel) : this(id)
    {
        UnitId = unitId;
        MetricId = metricId;
        InfluenceLevel = influenceLevel;
    }
    
    public static UnitMetric Create(Guid unitId, Guid metricId, int influenceLevel)
    {
        return new (Guid.NewGuid(), unitId, metricId, influenceLevel);
    }
}