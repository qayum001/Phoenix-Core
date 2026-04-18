using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Application.Teams.DTOs;

public class TeamDto(Team team){
    public string Id { get; } = team.Id.ToString();
    public string Name { get; } = team.Name.Value;
    public TeamType Type { get; } = team.Type;
    public int Level { get; } = 0;
};
