namespace Phoenix.Core.MessageBroker.Exceptions;

public class UncoveredMessageTypeException : Exception
{
    public UncoveredMessageTypeException(string message) : base(message){}
    public UncoveredMessageTypeException() : base("Attempt to send a message with uncovered type"){}
    
}