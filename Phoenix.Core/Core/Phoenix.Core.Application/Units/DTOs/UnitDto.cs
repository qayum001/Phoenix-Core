using Phoenix.Core.Application.Teams.DTOs;
using Phoenix.Core.Domain.Units;

namespace Phoenix.Core.Application.Units.DTOs;

public class UnitDto(Unit unit)
{
    public Guid Id { get; } = unit.Id;
    public string Name { get; } = unit.Name.Value;
    public UnitSeverityDto Severity { get; } = new (unit.Severity);
    public UnitType Type { get; } = unit.UnitType;
    public IReadOnlyCollection<string> SubUnitsIds => unit.SubUnits.Select(e => e.Id.ToString()).ToList();
    public IReadOnlyCollection<TeamDto> Teams =>
        unit.Teams.Select(e => new TeamDto(e)).ToList();
}
