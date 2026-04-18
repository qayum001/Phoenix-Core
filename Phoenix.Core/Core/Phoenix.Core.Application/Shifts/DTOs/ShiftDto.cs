using Phoenix.Core.Application.Teams.DTOs;
using Phoenix.Core.Application.Users.DTOs;
using Phoenix.Core.Domain.Shifts;

namespace Phoenix.Core.Application.Shifts.DTOs;

public class ShiftDto(Shift shift)
{
    public Guid Id { get; } = shift.Id;
    public DateTime StartTime { get; } = shift.StartDateTime;
    public DateTime EndTime { get; } = shift.EndDateTime;
    public UserDto User { get; } = new (shift.User);
    public TeamDto Team { get; } = new (shift.Team);
    public DutyType DutyType { get; } = shift.Type;
}