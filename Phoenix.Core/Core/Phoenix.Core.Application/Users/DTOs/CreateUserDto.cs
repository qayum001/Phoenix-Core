namespace Phoenix.Core.Application.Users.DTOs;

public record CreateUserDto(
    string Name,
    string Surname,
    string Email,
    string Login,
    string Password,
    string Role,
    string PhoneNumber
);