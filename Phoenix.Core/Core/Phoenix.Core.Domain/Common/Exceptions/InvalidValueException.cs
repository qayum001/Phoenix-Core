namespace Phoenix.Core.Domain.Common.Exceptions;

public class InvalidValueException : Exception
{
    public InvalidValueException(string message) : base(message) { }
    public InvalidValueException() : base("Not valid value") { }
}