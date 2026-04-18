using MediatR;

namespace Phoenix.Core.Domain.Releases.Events;

public record ForcedReleaseApprovalDomainEvent(Release Release) : INotification;