using Phoenix.Core.Domain.Common.Exceptions;

namespace Phoenix.Core.Domain.Common.Values;

public class Ratio
{
    public double Value { get; init; }

    public Ratio(double value)
    {
        if (value is < 0.0 or > 1.0)
            throw new InvalidValueException("Value must be between 0.0 and 1.0");
    }
}