using Phoenix.Core.Domain.Units;

namespace Phoenix.Core.Application.Units.DTOs;

public class SmallUnitDto(Unit unit)
{
    public string Id { get; init; } = unit.Id.ToString();
    public string Name { get; init; } = unit.Name.Value;
    public UnitSeverityDto Severity { get; init; } = new (unit.Severity);
    public UnitType Type { get; init; } = unit.UnitType;
}
