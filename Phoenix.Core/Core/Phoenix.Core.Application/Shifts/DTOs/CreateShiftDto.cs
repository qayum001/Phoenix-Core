using Phoenix.Core.Domain.Shifts;

namespace Phoenix.Core.Application.Shifts.DTOs;

public record CreateShiftDto(
    DateTime StartDate,
    DateTime EndDate,
    Guid UserId,
    Guid TeamId,
    DutyType DutyType);