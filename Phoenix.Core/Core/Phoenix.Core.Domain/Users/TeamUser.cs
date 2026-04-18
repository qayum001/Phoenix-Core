using Phoenix.Core.Domain.Abstractions;

namespace Phoenix.Core.Domain.Users;

public class TeamUser : KeylessEntity
{
    private readonly List<TeamUserRole> _roles = [ ];
    
    public Guid TeamId { get; init; }
    public Team Team { get; private set; }
    public Guid UserId { get; private set; }
    public User User { get; private set; }
    public IReadOnlyCollection<TeamUserRole> Roles => _roles;
    public bool IsDutyAllowed  { get; set; } // TODO: to private set;
    public bool IsOnDuty { get; set; }

    private TeamUser() { }
    public TeamUser(Team team, User user, bool isOnDuty, List<TeamUserRole> roles)
    {
        TeamId = team.Id;
        Team = team;
        UserId = user.Id;
        User = user;
        IsOnDuty = isOnDuty;
        
        _roles.AddRange(roles);
    }
}