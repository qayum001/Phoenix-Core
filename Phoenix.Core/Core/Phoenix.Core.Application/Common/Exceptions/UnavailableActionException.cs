namespace Phoenix.Core.Application.Common.Exceptions;

public class UnavailableActionException : Exception
{
    public UnavailableActionException(string message) : base(message) { }
    public UnavailableActionException() : base("Unavailable action") { }
}