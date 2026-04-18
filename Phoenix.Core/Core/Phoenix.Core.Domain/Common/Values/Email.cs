using System.Text.RegularExpressions;
using Phoenix.Core.Domain.Common.Exceptions;

namespace Phoenix.Core.Domain.Common.Values;

public class Email
{
    public string Value { get; }

    public Email(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new InvalidValueException("Email cannot be null or whitespace");
        if (!IsEmail(value))
            throw new InvalidValueException("Invalid email address");
        Value = value;
    }

    private static bool IsEmail(string input)
    {
        const string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(input, emailPattern, RegexOptions.IgnoreCase);
    }
}