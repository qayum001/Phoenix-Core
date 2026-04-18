using Phoenix.Core.Domain.Users;

namespace Phoenix.Core.Application.Users.DTOs;

public class UserDto(User user)
{
    public Guid Id { get; } = user.Id;
    public string Name { get; } = user.Name.Value;
    public string Login { get; } = user.Login.Value;
    public string Email { get; } = user.Email.Value;
    public string Surname { get; } = user.Surname.Value;
    public string Role { get; } = user.Role.Value;
    public string PhoneNumber { get; } = user.Phone.Value;
}