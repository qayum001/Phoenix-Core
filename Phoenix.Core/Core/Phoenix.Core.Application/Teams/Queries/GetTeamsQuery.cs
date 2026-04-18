using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Teams.DTOs;

namespace Phoenix.Core.Application.Teams.Queries;

public record GetTeamsQuery : IRequest<List<TeamDto>>;
    
internal class GetTeamsHandler(IApplicationDbContext context) : IRequestHandler<GetTeamsQuery, List<TeamDto>>
{
    public async Task<List<TeamDto>> Handle(GetTeamsQuery request, CancellationToken cancellationToken)
    {
        return await context.Teams
            .Select(e => new TeamDto(e))
            .ToListAsync(cancellationToken);
    }
}