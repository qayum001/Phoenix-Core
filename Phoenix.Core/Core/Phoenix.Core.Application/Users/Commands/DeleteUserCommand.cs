using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;

namespace Phoenix.Core.Application.Users.Commands;

public record DeleteUserCommand(Guid Id) : IRequest;

internal class DeleteUserCommandHandler(IApplicationDbContext context) : IRequestHandler<DeleteUserCommand>
{
    public async Task Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        await context.Users.Where(u => u.Id == request.Id).ExecuteDeleteAsync(cancellationToken);
    }
}