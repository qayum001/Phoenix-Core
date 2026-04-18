using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;

namespace Phoenix.Core.Application.Shifts.Commands;

/// <summary>
/// Delete shift manually
/// </summary>
public record DeleteShiftCommand(Guid Id) : IRequest;

internal class DeleteShiftCommandHandler(
    IApplicationDbContext context) : IRequestHandler<DeleteShiftCommand>
{
    public async Task Handle(DeleteShiftCommand request, CancellationToken cancellationToken)
    {
        await context.Shifts.Where(e => e.Id == request.Id).ExecuteDeleteAsync(cancellationToken);
        
        await context.SaveChangesAsync(cancellationToken);
    }
}