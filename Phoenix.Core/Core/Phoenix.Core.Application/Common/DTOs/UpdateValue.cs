namespace Phoenix.Core.Application.Common.DTOs;
/// <summary>
/// Used to update models properties values
/// </summary>
/// <param name="Value">The updated value (maybe null if <paramref name="HasValue"/> is false)</param>
/// <param name="HasValue">Indicates whether a new value was explicitly provided</param>
/// <typeparam name="T">Value Type</typeparam>
public record UpdateValue<T>(T Value, bool HasValue);