namespace Phoenix.Core.Application.Units.Exceptions;

public class UnitNotFoundException : Exception
{
    public UnitNotFoundException(string message) : base(message){}
    public UnitNotFoundException() : base("Unit not found"){}
}