using MediatR;
using Microsoft.EntityFrameworkCore;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Users.DTOs;

namespace Phoenix.Core.Application.Users.Queries;

public record GetUsersQuery : IRequest<List<UserDto>>;

internal class GetUsersQueryHandler(IApplicationDbContext context) : IRequestHandler<GetUsersQuery, List<UserDto>>
{
    public async Task<List<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        return await context.Users.Select(e => new UserDto(e)).ToListAsync(cancellationToken);
    }
}