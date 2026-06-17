using System.CommandLine;

namespace CommandBus.Abstractions.Models;

/// <summary>
/// Describes the shape of a single positional argument within a command.
/// </summary>
public sealed record ArgumentSchema
{
    /// <summary>
    /// The name of the argument as it appears in help text.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// The CLR type name that this argument expects (e.g. "String", "Int32").
    /// </summary>
    public required string Type { get; init; }

    /// <summary>
    /// An optional human-readable description shown in help output.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// The arity constraint for this argument, controlling how many values are accepted.
    /// </summary>
    public required ArgumentArity? Arity { get; init; }
}
