using MediatR;

namespace Phoenix.Core.Domain.Releases.Events;

public record ApprovedReleaseDomainEvent(Release Release) : INotification;