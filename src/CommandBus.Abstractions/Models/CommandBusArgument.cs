namespace CommandBus.Abstractions.Models;

/// <summary>
/// Represents a named argument and its value as part of a command bus request.
/// This is typically a key-value pair like "--output somefile.txt".
/// </summary>
public sealed class CommandBusArgument
{
    /// <summary>
    /// The argument name or flag (e.g. "--output" or "-o").
    /// </summary>
    public required string Argument { get; init; }

    /// <summary>
    /// The value associated with this argument.
    /// </summary>
    public required string Value { get; init; }

    /// <summary>
    /// Deconstructs this instance into its argument name and value components.
    /// </summary>
    public void Deconstruct(out string argument, out string value)
    {
        argument = Argument;
        value = Value;
    }
}
