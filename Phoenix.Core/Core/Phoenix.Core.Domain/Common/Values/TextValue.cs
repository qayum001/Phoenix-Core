using Phoenix.Core.Domain.Common.Exceptions;

namespace Phoenix.Core.Domain.Common.Values;

public class TextValue
{
    public string Value { get; private set; }

    public TextValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidValueException("Value cannot be null or whitespace");
        Value = value;
    }
}