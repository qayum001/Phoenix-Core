using Phoenix.Core.Domain.Units;

namespace Phoenix.Core.Application.Units.DTOs;

public record CreateUnitDto(string Name, string Description, Guid SeverityId,
    UnitType Type, Guid? ParentId, UnitConsumerType UnitConsumerType, List<UnitDependenceDto> DependedOnUnits);