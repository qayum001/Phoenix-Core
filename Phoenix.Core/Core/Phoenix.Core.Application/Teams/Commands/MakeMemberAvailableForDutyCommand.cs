using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Teams.Exceptions;

namespace Phoenix.Core.Application.Teams.Commands;

public record MakeMemberAvailableForDutyCommand(Guid TeamId, Guid UserId) : IRequest;

internal class MakeMemberAvailableForDutyCommandHandler(IApplicationDbContext context) : IRequestHandler<MakeMemberAvailableForDutyCommand>
{
    public async Task Handle(MakeMemberAvailableForDutyCommand request, CancellationToken cancellationToken)
    {
        var team = await context.Teams.Include(e => e.Members)
            .Include(e => e.Members)
            .FirstOrDefaultAsync(e => e.Id == request.TeamId, cancellationToken);
        if (team is null)
            throw new TeamNotFoundException("Team not found");
        team.AddUserToShifting(request.UserId);
        
        await context.SaveChangesAsync(cancellationToken);
    }
}