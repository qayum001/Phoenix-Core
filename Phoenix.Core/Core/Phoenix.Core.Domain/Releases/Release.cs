using Phoenix.Core.Domain.Abstractions;
using Phoenix.Core.Domain.Common.Values;
using Phoenix.Core.Domain.Releases.Events;
using Phoenix.Core.Domain.Releases.Exceptions;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Domain.Releases;

public class Release : BaseEntity // done
{
    private readonly List<ReleaseApprover> _approvers = [ ];

    public TextValue Title { get; private set; }
    public TextValue Description { get; private set; }
    public TextValue Steps { get; private set; }
    public uint Downtime { get; private set; }
    public bool IsRevertable { get; private set; }
    public DateTime? StartDate { get; private set; }
    public DateTime? EndDate { get; private set; }
    public DateTime PlannedStartDate { get; private set; }
    public DateTime PlannedEndDate { get; private set; }
    public ReleaseStatus Status { get; private set; }
    public ReleaseSeverity Severity { get; private set; }
    public ReleaseType Type { get; private set; }
    public User RequestedBy { get; private set; }
    public User Maintainer { get; private set; }
    public bool IsReleaseApproved { get; private set; }
    public IReadOnlyList<ReleaseApprover> Approvers => _approvers;

    private Release(Guid id) : base(id) { }
    
    public Release(Guid id, string title, string description, string steps,
        uint downtime, bool isRevertable, DateTime? startDate, DateTime? endDate,
        DateTime plannedStartDate, DateTime plannedEndDate, ReleaseStatus status,
        ReleaseSeverity severity, ReleaseType type, List<ReleaseApprover> approvers,
        User requestedBy, User maintainer) : base(id)
    {
        Title = new (title);
        Description = new (description);
        Steps = new (steps);
        Downtime = downtime;
        IsRevertable = isRevertable;
        StartDate = startDate;
        EndDate = endDate;
        PlannedStartDate = plannedStartDate;
        PlannedEndDate = plannedEndDate;
        Status = status;
        Severity = severity;
        Type = type;
        RequestedBy = requestedBy;
        Maintainer = maintainer;
        
        _approvers.AddRange(approvers);
    }

    // Note: Force update should be available for "admins" and force approve request should be authorized via gateway
    // вообще не знаю насколько это надо. Просто при обработке ивент ApprovedReleaseDomainEvent будет использоваться это же метод,
    // если вовремя обработки ивента стало ясно что это был последнее разрешение
    public void Approve(bool force = false)
    {
        if (force)
        {
            IsReleaseApproved = true;
            AddEvent(new ForcedReleaseApprovalDomainEvent(this));
            return;
        }
        
        var isAllUsersApproved = Approvers.All(approver => approver.IsApproved == ApprovalType.Approved);
        if (!isAllUsersApproved)
            throw new DeniedReleaseApprovalException();
        
        AddEvent(new ApprovedReleaseDomainEvent(this));
    }
}

public enum ReleaseStatus
{
    WaitingForApproval,
    Planned,
    InProgress,
    Completed,
    Failed,
    Canceled,
}

public enum ReleaseSeverity
{
    Critical,
    Major,
    Minor,
}

public enum ReleaseType
{
    Configuration,
    Release,
    Works,
    Chaos,
    Other,
}