using Phoenix.Core.Domain.Units;

namespace Phoenix.Core.Application.Units.DTOs;

public record UnitDependenceDto(Guid DependedById, UnitDependencyType DependencyType);