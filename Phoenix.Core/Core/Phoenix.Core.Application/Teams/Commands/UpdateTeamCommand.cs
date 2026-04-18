using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Teams.DTOs;
using Phoenix.Core.Application.Teams.Exceptions;

namespace Phoenix.Core.Application.Teams.Commands;

public record UpdateTeamCommand(UpdateTeamDto Dto) : IRequest<TeamDto>;

internal class UpdateTeamCommandHandler(IApplicationDbContext context) : IRequestHandler<UpdateTeamCommand, TeamDto>
{
    public async Task<TeamDto> Handle(UpdateTeamCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        
        var team = await context.Teams.FirstOrDefaultAsync(e => e.Id ==dto.Id, cancellationToken);
        if (team is null) 
            throw new TeamNotFoundException("No team founc to update");
        
        if (dto.Name.HasValue)
            team.UpdateName(dto.Name.Value);
        if (dto.Type is not null)
            team.UpdateType(dto.Type.Value);
        
        await context.SaveChangesAsync(cancellationToken);

        return new(team);
    }
}
