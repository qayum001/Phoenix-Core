using Phoenix.Core.Domain.Abstractions;
using Phoenix.Core.Domain.Events;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Domain.Shifts;

public class Shift : BaseEntity
{
    public DutyType Type { get; init; }
    public User User { get; init;  }
    public Team Team { get; init;  }
    public DateTime StartDateTime { get; init; }
    public DateTime EndDateTime { get; init; }
    
    private Shift(Guid id) : base(id) { }

    private Shift(Guid id, DateTime startDateTime, DateTime endDateTime, Team team, User user, DutyType type) : base(id)
    {
        StartDateTime = DateTime.SpecifyKind(startDateTime, DateTimeKind.Utc);
        EndDateTime = DateTime.SpecifyKind(endDateTime, DateTimeKind.Utc);
        Team = team;
        User = user;
        Type = type;

        AddEvent(new ShiftCreatedDomainEvent(this));
    }

    public static Shift Create(DateTime startDateTime, DateTime endDateTime, Team team, User user, DutyType type)
    {
        return new Shift(Guid.NewGuid(), startDateTime, endDateTime, team, user, type);
    }
}