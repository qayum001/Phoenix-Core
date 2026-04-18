using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;

namespace Phoenix.Core.Application.Units.Commands;

public record DeleteUnitCommand(Guid Id) : IRequest;

internal class DeleteUnitCommandHandler(IApplicationDbContext context) : IRequestHandler<DeleteUnitCommand>
{
    public async Task Handle(DeleteUnitCommand request, CancellationToken cancellationToken)
    {
        await context.Units.Where(e => e.Id == request.Id).ExecuteDeleteAsync(cancellationToken);
    }
}