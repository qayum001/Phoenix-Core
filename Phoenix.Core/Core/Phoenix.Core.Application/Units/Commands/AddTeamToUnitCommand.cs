using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Teams.Exceptions;
using Phoenix.Core.Application.Units.DTOs;
using Phoenix.Core.Application.Units.Exceptions;

namespace Phoenix.Core.Application.Units.Commands;

public record AddTeamToUnitCommand(Guid UnitId, Guid TeamId) : IRequest<UnitDto>;

internal class AddTeamToUnitCommandHandler(IApplicationDbContext context) : IRequestHandler<AddTeamToUnitCommand, UnitDto>
{
    public async Task<UnitDto> Handle(AddTeamToUnitCommand request, CancellationToken cancellationToken)
    {
        var unit = await context.Units.FirstOrDefaultAsync(e => e.Id == request.UnitId, cancellationToken);
        if (unit is null)
            throw new UnitNotFoundException("Unit not found while adding team to unit");

        var team = await context.Teams.FirstOrDefaultAsync(e => e.Id == request.TeamId, cancellationToken);
        if (team is null)
            throw new TeamNotFoundException("Team not found while adding team to unit");

        unit.AddTeam(team);
        await context.SaveChangesAsync(cancellationToken);

        return new(unit);
    }
}