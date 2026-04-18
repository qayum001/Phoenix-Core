namespace Phoenix.Core.Application.Users.Exceptions;

public class UserNotFoundException : Exception
{
    public UserNotFoundException(string message) : base(message){}
    public UserNotFoundException() : base("User not found"){}
}