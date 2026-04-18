using Phoenix.Core.Domain.Abstractions;
using Phoenix.Core.Domain.Releases.Events;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Domain.Releases;

public class ReleaseApprover : KeylessEntity
{
    private ApprovalType _approvalType;
    
    public Guid UserId { get; init; }
    public User User { get; init; }
    public Guid ReleaseId { get; init; }
    public Release Release { get; init; }
    public DateTime? DecisionDate { get; private set; } 
    public ApprovalType IsApproved
    {
        get => _approvalType;
        set
        {
            _approvalType = value;
            // Пока тут нет обработки случаев типа из Rejected в Approved или наоборот
            // потом добавлю если нужна будет доп логика на такие кейсы
            switch (value)
            {
                case ApprovalType.Approved:
                    AddEvent(new ApprovalIsGivenDomainEvent(this));
                    DecisionDate = DateTime.UtcNow;
                    break;
                case ApprovalType.Rejected:
                    AddEvent(new RejectedReleaseDomainEvent(this));
                    DecisionDate = DateTime.UtcNow;
                    break;
                case ApprovalType.Pending:
                    // хз надо такое или нет
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(value), value, null);
            }
        }
    }
    
    private ReleaseApprover() { }

    public ReleaseApprover(User user, Release release)
    {
        UserId = user.Id;
        User = user;
        ReleaseId = release.Id;
        Release = release;
        
        _approvalType = ApprovalType.Approved;
    }
}

public enum ApprovalType
{
    Approved,
    Rejected,
    Pending
}