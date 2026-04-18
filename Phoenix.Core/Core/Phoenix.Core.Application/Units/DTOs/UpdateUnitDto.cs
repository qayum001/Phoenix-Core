using Phoenix.Core.Application.Common.DTOs;

namespace Phoenix.Core.Application.Units.DTOs;

public record UpdateUnitDto(
    Guid UnitId,
    UpdateValue<string> NewName,
    Guid? NewSeverityId,
    UpdateValue<List<Guid>> SubUnitIds);