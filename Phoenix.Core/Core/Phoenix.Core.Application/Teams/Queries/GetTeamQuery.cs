using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Teams.DTOs;
using Phoenix.Core.Application.Teams.Exceptions;

namespace Phoenix.Core.Application.Teams.Queries;

public record GetTeamQuery(Guid Id) : IRequest<TeamWithMembersDto>;

internal class GetTeamQueryHandler(IApplicationDbContext context) : IRequestHandler<GetTeamQuery, TeamWithMembersDto>
{
    public async Task<TeamWithMembersDto> Handle(GetTeamQuery request, CancellationToken cancellationToken)
    {
        var team = await context.Teams.Include(e => e.Members).FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);
        if (team is null) 
            throw new TeamNotFoundException();
        
        var membersDto = team.Members.Select(e => new TeamMemberDto(e)).ToList();
        
        return new (new (team), membersDto);
    }
}
