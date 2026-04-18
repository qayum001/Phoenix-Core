using MediatR;
using Phoenix.Core.Application.Common;
using Phoenix.Core.Application.Users.DTOs;
using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Application.Users.Commands;

public record CreateUserCommand(CreateUserDto Dto) : IRequest<UserDto>;

internal class CreateUserCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateUserCommand, UserDto>
{
    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var dto = request.Dto;
        
        var id = Guid.NewGuid();
        var user = new User(id, dto.Email, dto.Password, dto.Login, dto.Name, dto.Surname, dto.Role, dto.PhoneNumber, false);
        
        await context.Users.AddAsync(user, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return new (user);
    }
}