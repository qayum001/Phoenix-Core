namespace Phoenix.Core.Application.Common.Exceptions;

public class AlreadyExistsException : Exception
{
    public AlreadyExistsException(string message) : base(message) { }
    public AlreadyExistsException() : base("Already exists") { }
}