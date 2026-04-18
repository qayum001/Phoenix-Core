using MediatR;

namespace Phoenix.Core.Domain.Releases.Events;

public class RejectedReleaseDomainEvent(ReleaseApprover releaseApprover) : INotification;