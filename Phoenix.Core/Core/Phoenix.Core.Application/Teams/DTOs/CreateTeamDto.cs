using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Application.Teams.DTOs;

public record CreateTeamDto(string Name, TeamType TeamType);