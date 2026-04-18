using Phoenix.Core.Domain.Common.Exceptions;

namespace Phoenix.Core.Domain.Common.Values;

public class PhoneNumber
{
    /// <summary>
    /// Represents a phone number as a digit set. At least 4 numbers
    /// </summary>
    public string Value { get; }
    
    /// <summary>
    /// Value object for a phone number.
    /// Converts given value to a digit set
    /// </summary>
    /// <param name="value">Phone number</param>
    /// <exception cref="InvalidValueException">Final digit set must contain at least 4 numbers</exception>
    public PhoneNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidValueException("Phone Number cannot be null or whitespace");
        
        value = NormalizePhone(value);
        if (value.Length < 4)
            throw new InvalidValueException("Phone Number must be at least 4 characters");
        
        Value = value;
    }
    
    private static string NormalizePhone(string input)
    {
        return new string(input.Where(char.IsDigit).ToArray());
    }
}