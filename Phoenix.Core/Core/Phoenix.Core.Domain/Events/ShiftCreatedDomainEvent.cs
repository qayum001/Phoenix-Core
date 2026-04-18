using MediatR;
using Phoenix.Core.Domain.Shifts;

namespace Phoenix.Core.Domain.Events;

public record ShiftCreatedDomainEvent(Shift Shift) : INotification;