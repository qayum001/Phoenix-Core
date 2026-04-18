using Phoenix.Core.Domain.Shifts;

namespace Phoenix.Core.MessageBroker.Messages;

public class ShiftMessage(Shift shift)
{
    public Guid Id { get; } = shift.Id;
    public DutyType DutyType { get; } = shift.Type;
    public DateTime StartDate { get; } = shift.StartDateTime;
    public DateTime EndDate { get; } = shift.EndDateTime;
    public Guid TeamId { get; } = shift.Team.Id;
    public Guid UserId { get; } = shift.User.Id;
}