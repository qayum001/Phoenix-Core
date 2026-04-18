using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Users.DTOs;
using Phoenix.Core.Application.Users.Exceptions;
namespace Phoenix.Core.Application.Users.Queries;

public record GetUserQuery(Guid Id) : IRequest<UserDto>;

internal class GetUserQueryHandler(IApplicationDbContext context) : IRequestHandler<GetUserQuery, UserDto>
{
    public async Task<UserDto> Handle(GetUserQuery request, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);
        
        if (user is null) throw new UserNotFoundException();
        
        return new(user);
    }
}