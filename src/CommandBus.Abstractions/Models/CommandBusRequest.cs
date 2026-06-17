namespace CommandBus.Abstractions.Models;

/// <summary>
/// A structured request that identifies which command to run, along with any
/// arguments and flags to pass along. Used by the JSON endpoint.
/// </summary>
public sealed class CommandBusRequest
{
    /// <summary>
    /// The command (and optional subcommand) to execute, space-separated.
    /// For example: "remote add" or "branch".
    /// </summary>
    public required string Command { get; init; }

    /// <summary>
    /// Named arguments to pass to the command. Each entry is a key-value pair
    /// that gets expanded into the argument list.
    /// </summary>
    public IReadOnlyList<CommandBusArgument> Arguments { get; init; } = [];

    /// <summary>
    /// Boolean flags to include in the invocation (e.g. "--force", "--verbose").
    /// </summary>
    public IReadOnlyList<string> Flags { get; init; } = [];
}
