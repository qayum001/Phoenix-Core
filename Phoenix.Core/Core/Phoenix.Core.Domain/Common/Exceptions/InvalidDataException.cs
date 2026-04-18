namespace Phoenix.Core.Domain.Common.Exceptions;

public class InvalidDataExceptionException : Exception
{
    public InvalidDataExceptionException(string message) : base(message) { }
    public InvalidDataExceptionException() : base("Not valid data") { }
}