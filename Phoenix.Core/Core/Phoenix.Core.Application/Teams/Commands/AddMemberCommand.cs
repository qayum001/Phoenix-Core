using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Teams.DTOs;
using Phoenix.Core.Application.Teams.Exceptions;
using Phoenix.Core.Application.Users.Exceptions;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Application.Teams.Commands;

/// <summary>
/// Add new member to team
/// </summary>
/// <param name="TeamId">Team to add new member</param>
/// <param name="NewMemberId">Member to add</param>
/// <param name="RoleIds">Roles to assign to the member</param>
public record AddMemberCommand(Guid TeamId, Guid NewMemberId, IReadOnlyCollection<Guid> RoleIds)
    : IRequest<TeamWithMembersDto>;

internal class AddMemberCommandHandler(IApplicationDbContext context) : IRequestHandler<AddMemberCommand, TeamWithMembersDto>
{
    public async Task<TeamWithMembersDto> Handle(AddMemberCommand request, CancellationToken cancellationToken)
    {
        var team = await context.Teams.Include(e => e.Members)
            .FirstOrDefaultAsync(e => e.Id == request.TeamId, cancellationToken);
        if (team == null)
            throw new TeamNotFoundException("No team found to add new member");
        
        // TODO: херня, нужен другой подход
        //if (team.Members.All(m => m.Id != request.MemberId))
        //    throw new Exception($"Only team members can add new users to team");
        
        var user = await context.Users
            .FirstOrDefaultAsync(e => e.Id == request.NewMemberId, cancellationToken);
        if (user is null)
            throw new UserNotFoundException("No user found to add new member");
        
        var roles = request.RoleIds.Count == 0
            ? new List<TeamUserRole>()
            : await context.TeamUserRoles
                .Where(e => request.RoleIds.Contains(e.Id))
                .ToListAsync(cancellationToken);

        team.AddMember(user, roles);

        var membersDto = team.Members.Select(e => new TeamMemberDto(e)).ToList();

        await context.SaveChangesAsync(cancellationToken);
        
        return new (new(team), membersDto);
    }
}
