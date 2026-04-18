namespace Phoenix.Core.Domain.Common.Values;

/// <summary>
/// Positive double)
/// </summary>
public class PositiveNumber
{
    public double Value { get; init; }

    public PositiveNumber(double value)
    {
        if (value < 0)
            throw new InvalidDataException("Numeric value cannot be negative");
    }
}