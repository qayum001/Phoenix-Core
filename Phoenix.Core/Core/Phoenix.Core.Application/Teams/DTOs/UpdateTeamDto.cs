using Phoenix.Core.Application.Common.DTOs;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Application.Teams.DTOs;

public record UpdateTeamDto(Guid Id, UpdateValue<string> Name, TeamType? Type);
