using System.CommandLine;

namespace CommandBus.Abstractions.Models;

/// <summary>
/// Describes a single option (named parameter) that a command can accept.
/// Think of these as the --flags you'd pass on a CLI.
/// </summary>
public sealed record OptionSchema
{
    /// <summary>
    /// The primary name of this option (e.g. "output").
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Any alternative names that also map to this option (e.g. "-o" for "--output").
    /// </summary>
    public ICollection<string> Aliases { get; init; } = [];

    /// <summary>
    /// The CLR type name that this option expects (e.g. "String", "Boolean").
    /// </summary>
    public required string Type { get; init; }

    /// <summary>
    /// Whether this option must be provided for the command to execute.
    /// </summary>
    public required bool Required { get; init; }

    /// <summary>
    /// Indicates whether a default value kicks in when the option isn't explicitly specified.
    /// </summary>
    public bool HasDefaultValue { get; init; }

    /// <summary>
    /// An optional human-readable description for help output.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// The arity constraint controlling how many values this option will accept.
    /// </summary>
    public required ArgumentArity Arity { get; init; }
}
