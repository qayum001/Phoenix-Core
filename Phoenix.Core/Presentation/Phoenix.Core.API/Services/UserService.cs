using Grpc.Core;
using MediatR;
using Phoenix.Core.Application.Users.Commands;
using Phoenix.Core.Application.Users.DTOs;
using Phoenix.Core.Application.Users.Queries;

namespace Phoenix.Core.API.Services;

public class UserService(IMediator mediator) : Phoenix.UserService.UserServiceBase
{
    public override async Task<UserResponse> CreateUser(CreateUserRequest request, ServerCallContext context)
    {
        try
        {
            var dto = new CreateUserDto(request.Name, request.Surname, request.Email, request.Login, request.Password,
                request.Role, request.MobilePhone);
        
            var user = await mediator.Send(new CreateUserCommand(dto));
        
            return new UserResponse
            {
                Id = new Id { Id_ = user.Id.ToString() },
                Name = user.Name,
                Surname = user.Surname,
                Email = user.Email,
                Login = user.Login,
                Role = user.Role,
                MobilePhone = user.PhoneNumber
            };
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    public override async Task<Empty> DeleteUser(Id request, ServerCallContext context)
    {
        try
        {
            var command = new DeleteUserCommand(Guid.Parse(request.Id_));
            await mediator.Send(command);
        
            return new Empty();
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    public override async Task<UserResponse> GetUser(Id request, ServerCallContext context)
    {
        try
        {
            var query = new GetUserQuery(Guid.Parse(request.Id_));
            var userDto = await mediator.Send(query);
        
            return new UserResponse
            {
                Id = new Id { Id_ = userDto.Id.ToString() },
                Name = userDto.Name,
                Login = userDto.Login,
                Email = userDto.Email,
                Surname = userDto.Surname,
                Role = userDto.Role,
                MobilePhone = userDto.PhoneNumber
            }; 
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }

    public override async Task<UsersResponse> GetUsers(Empty request, ServerCallContext context)
    {
        try
        {
            var query = new GetUsersQuery();
            var userDtos = await mediator.Send(query);

            var usersResponse = new UsersResponse();
        
            userDtos.ForEach(u => usersResponse.Users.Add(
                new UserResponse
                {
                    Id = new Id { Id_ = u.Id.ToString() },
                    Name = u.Name,
                    Login = u.Login,
                    Email = u.Email,
                    MobilePhone = u.PhoneNumber,
                    Role = u.Role,
                    Surname = u.Surname,
                }
            ));
            
            return usersResponse;
        }
        catch (Exception e)
        {
            throw new RpcException(new Grpc.Core.Status(StatusCode.Internal, e.Message));
        }
    }
}
