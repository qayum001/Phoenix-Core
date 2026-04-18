namespace Phoenix.Core.Application.Teams.DTOs;

public record TeamWithMembersDto(TeamDto Team, List<TeamMemberDto> TeamMembers);