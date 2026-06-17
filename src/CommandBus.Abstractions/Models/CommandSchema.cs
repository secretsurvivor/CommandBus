namespace CommandBus.Abstractions.Models;

/// <summary>
/// Describes the full structure of a command, including its options, positional
/// arguments, and any nested subcommands. This forms the tree you get back from
/// the /schema endpoint.
/// </summary>
public sealed record CommandSchema
{
    /// <summary>
    /// The command name as registered in the command tree.
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// A short description of what this command does, if one was provided at registration time.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// All options (named parameters) that this command accepts.
    /// </summary>
    public required IReadOnlyList<OptionSchema> Options { get; init; }

    /// <summary>
    /// Positional arguments that this command accepts.
    /// </summary>
    public required IReadOnlyList<ArgumentSchema> Arguments { get; init; }

    /// <summary>
    /// Nested subcommands under this command (e.g. "remote" has "add", "remove", etc.).
    /// </summary>
    public required IReadOnlyList<CommandSchema> Subcommands { get; init; }
}
