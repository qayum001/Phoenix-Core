using Phoenix.Core.Domain.Units;

namespace Phoenix.Core.Application.Units.DTOs;

public class UnitSeverityDto(UnitSeverity unitSeverity)
{
    public Guid Id { get; } = unitSeverity.Id;
    public string Name { get; } = unitSeverity.Name.Value;
    public string Description { get; } = unitSeverity.Description.Value;
    public double Coefficient { get; } = unitSeverity.Coefficient.Value;
}