using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Application.Teams.DTOs;

public class TeamMemberDto(TeamUser teamUser)
{
    public string Id { get; } = teamUser.UserId.ToString();
    public string Name { get; } = teamUser.User.Name.Value;
    public IReadOnlyCollection<string> RoleIds { get; } =
        teamUser.Roles.Select(e => e.Id.ToString()).ToList();
}
