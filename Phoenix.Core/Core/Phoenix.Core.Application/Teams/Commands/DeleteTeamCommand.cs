using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;

namespace Phoenix.Core.Application.Teams.Commands;

public record DeleteTeamCommand(Guid TeamId) : IRequest;

internal class DeleteTeamCommandHandler(IApplicationDbContext context) : IRequestHandler<DeleteTeamCommand>
{
    public async Task Handle(DeleteTeamCommand request, CancellationToken cancellationToken)
    {
        await context.Teams
            .Where(e => e.Id == request.TeamId)
            .ExecuteDeleteAsync(cancellationToken);
    }
}