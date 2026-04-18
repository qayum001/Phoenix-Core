namespace Phoenix.Core.Application.Teams.Exceptions;

public class TeamNotFoundException : Exception
{
    public TeamNotFoundException(string message) : base(message){}
    public TeamNotFoundException() : base("Team not found"){}
}