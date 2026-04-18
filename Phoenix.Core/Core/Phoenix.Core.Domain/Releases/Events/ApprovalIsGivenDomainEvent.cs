using MediatR;

namespace Phoenix.Core.Domain.Releases.Events;

/// <summary>
/// Triggered when responsible user approves release 
/// </summary>
/// <param name="ReleaseApprover"></param>
public record ApprovalIsGivenDomainEvent(ReleaseApprover ReleaseApprover) : INotification;