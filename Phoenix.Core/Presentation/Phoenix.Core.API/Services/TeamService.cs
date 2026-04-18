using Grpc.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Teams.Commands;
using Phoenix.Core.Application.Teams.DTOs;
using Phoenix.Core.Application.Teams.Queries;
using DomainTypes = Phoenix.Core.Domain.Users;

namespace Phoenix.Core.API.Services;

public class TeamService(IMediator mediator, IApplicationDbContext dbContext) : Phoenix.TeamService.TeamServiceBase
{
    public override async Task<TeamWithMembersResponse> AddNewMember(AddNewMemberRequest request,
        ServerCallContext context)
    {
        var teamId = Guid.TryParse(request.TeamId?.Id_, out var tId) ? tId : Guid.Empty;
        var memberId = Guid.TryParse(request.MemberId?.Id_, out var nId) ? nId : Guid.Empty;
        var roleIds = await ResolveRoleIdsAsync(request.Role, context.CancellationToken);

        var dto = new AddMemberCommand(teamId, memberId, roleIds);
        var response = await mediator.Send(dto);

        return ToTeamWithMembersResponse(response);
    }

    public override async Task<Empty> MakeAvailableForDuty(MakeAvailableForDutyRequest request, ServerCallContext context)
    {
        try
        {
            var userId = Guid.TryParse(request.MemberId?.Id_, out var tId) ? tId : Guid.Empty;
            var teamId = Guid.TryParse(request.TeamId?.Id_, out var nId) ? nId : Guid.Empty;

            await mediator.Send(new MakeMemberAvailableForDutyCommand(teamId, userId));

            return new Empty();
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    public override async Task<TeamResponse> CreateTeam(CreateTeamRequest request, ServerCallContext context)
    {
        var dto = new CreateTeamDto(request.Name, MapTeamType(request.Type));
        var response = await mediator.Send(new CreateTeamCommand(dto));
        return ToTeamResponse(response);
    }

    public override async Task<Empty> DeleteTeam(Id request, ServerCallContext context)
    {
        var teamId = Guid.TryParse(request.Id_, out var tId) ? tId : Guid.Empty;
        await mediator.Send(new DeleteTeamCommand(teamId));
        
        return new();
    }

    public override async Task<TeamWithMembersResponse> GetTeam(Id request, ServerCallContext context)
    {
        var teamId = Guid.TryParse(request.Id_, out var tId) ? tId : Guid.Empty;
        var response = await mediator.Send(new GetTeamQuery(teamId));
        
        return ToTeamWithMembersResponse(response);
    }

    public override async Task<TeamsResponse> GetTeams(Empty request, ServerCallContext context)
    {
        var teams = await mediator.Send(new GetTeamsQuery());

        return new()
        {
            Teams = { teams.Select(ToTeamResponse) }
        };
    }

    public override async Task<TeamResponse> UpdateTeam(UpdateTeamRequest request, ServerCallContext context)
    {
        var teamId = Guid.TryParse(request.Id?.Id_, out var tId) ? tId : Guid.Empty;
        DomainTypes.TeamType? newType = request.Type?.HasNewValue == true
            ? MapTeamType(request.Type.Value)
            : null;
        var dto = new UpdateTeamDto(
            teamId,
            new(request.Name?.Value ?? string.Empty, request.Name?.HasNewValue ?? false),
            newType);
        
        var response = await mediator.Send(new UpdateTeamCommand(dto));
        
        return ToTeamResponse(response);
    }
    
    private static TeamWithMembersResponse ToTeamWithMembersResponse(TeamWithMembersDto team)
    {
        return new()
        {
            TeamResponse = ToTeamResponse(team.Team),
            Members =
            {
                team.TeamMembers.Select(e => new TeamMember
                {
                    Id = new Id { Id_ = e.Id },
                    Name = e.Name,
                    Role = string.Join(",", e.RoleIds)
                })
            }
        };
    }

    private static TeamResponse ToTeamResponse(TeamDto team)
    {
        return new()
        {
            Id = new Id { Id_ = team.Id },
            Name = team.Name,
            Type = MapTeamTypeToProto(team.Type),
            Level = team.Level,
        };
    }
    
    private static DomainTypes.TeamType MapTeamType(string requestType)
    {
        return requestType.Trim().ToLowerInvariant() switch
        {
            "sre" => DomainTypes.TeamType.SRE,
            "support" => DomainTypes.TeamType.Support,
            "development" => DomainTypes.TeamType.Development,
            "businessteam" => DomainTypes.TeamType.Business,
            "business" => DomainTypes.TeamType.Business,
            _ => DomainTypes.TeamType.Other
        };
    }

    private static string MapTeamTypeToProto(DomainTypes.TeamType teamType)
    {
        return teamType switch
        {
            DomainTypes.TeamType.SRE => "Sre",
            DomainTypes.TeamType.Support => "Support",
            DomainTypes.TeamType.Development => "Development",
            DomainTypes.TeamType.Business => "BusinessTeam",
            _ => "Other"
        };
    }

    // TODO: its a temporary solution
    private async Task<List<Guid>> ResolveRoleIdsAsync(string role, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(role))
            return [];

        if (Guid.TryParse(role, out var roleId))
            return [roleId];

        var roles = await dbContext.TeamUserRoles.ToListAsync(cancellationToken);
        return roles
            .Where(e => string.Equals(e.RoleName.Value, role, StringComparison.OrdinalIgnoreCase))
            .Select(e => e.Id)
            .ToList();
    }
}
