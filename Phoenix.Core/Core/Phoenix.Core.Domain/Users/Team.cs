using Phoenix.Core.Domain.Abstractions;
using Phoenix.Core.Domain.Common.Values;
using Phoenix.Core.Domain.Shifts;

namespace Phoenix.Core.Domain.Users;

public class Team : BaseEntity // done
{
    private readonly List<TeamUser> _users = [ ];
    
    public TextValue Name { get; private set; }
    public ShiftComposingType ShiftComposingType { get; set; } = ShiftComposingType.AllDay;
    public IReadOnlyList<TeamUser> Members => _users;
    public IReadOnlyList<TeamUser> OnDutyMembers => _users.Where(u => u.IsOnDuty).ToList();
    public IReadOnlyCollection<TeamUser> DutyAllowedMembers => _users.Where(u => u.IsDutyAllowed).ToList();
    public TeamType Type { get; private set; }
    
    private Team(Guid id) : base(id) {}
    private Team(Guid id, string name, TeamType type) : base(id)
    {
        Name = new (name);
        Type = type;
    }

    public static Team Create(Guid id, string name, TeamType type)
    {
        return new (id, name, type);
    }

    public void AddUserToShifting(Guid id)
    {
        var targetUser = Members.FirstOrDefault(u => u.UserId == id);
        if (targetUser == null)
            throw new InvalidOperationException($"User with id {id} was not found");
        
        targetUser.IsOnDuty = true;
    }
    
    public void UpdateName(string name)
    {
        if (name != Name.Value)
            Name = new (name);
    }

    public void UpdateType(TeamType type)
    {
        if (type != Type)
            Type = type;
    }
    
    public void AddMember(User user, List<TeamUserRole> roles)
    {
        if (Members.Any(e => e.UserId == user.Id))
            return;
        
        var teamUser = new TeamUser(this, user, false, roles);
        
        _users.Add(teamUser);
    }
    
    public void RemoveMember(Guid userId)
    {
        _users.RemoveAll(e => e.UserId == userId);
    }
}

public enum TeamType
{
    SRE,
    Support,
    Development,
    Business,
    Other
}
