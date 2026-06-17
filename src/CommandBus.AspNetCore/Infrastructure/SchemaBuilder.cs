using CommandBus.Abstractions.Models;
using System.CommandLine;

namespace CommandBus.AspNetCore.Infrastructure;

/// <summary>
/// Extension methods that walk the System.CommandLine tree and produce
/// our serializable schema models. Hidden commands/options/arguments are excluded.
/// </summary>
internal static class SchemaBuilder
{
    /// <summary>
    /// Converts a <see cref="Command"/> and all its descendants into a <see cref="CommandSchema"/>.
    /// </summary>
    public static CommandSchema BuildSchema(this Command command) => new CommandSchema
    {
        Name = command.Name,
        Description = command.Description,
        Options = [.. command.Options.Where(x => !x.Hidden).Select(BuildSchema)],
        Arguments = [.. command.Arguments.Where(x => !x.Hidden).Select(BuildSchema)],
        Subcommands = [.. command.Subcommands.Where(x => !x.Hidden).Select(BuildSchema)]
    };

    /// <summary>
    /// Maps a System.CommandLine <see cref="Option"/> to our <see cref="OptionSchema"/> representation.
    /// </summary>
    public static OptionSchema BuildSchema(this Option option) => new OptionSchema
    {
        Name = option.Name,
        Aliases = option.Aliases,
        Type = option.ValueType.Name,
        Required = option.Required,
        HasDefaultValue = option.HasDefaultValue,
        Description = option.Description,
        Arity = option.Arity,
    };

    /// <summary>
    /// Maps a System.CommandLine <see cref="Argument"/> to our <see cref="ArgumentSchema"/> representation.
    /// </summary>
    public static ArgumentSchema BuildSchema(this Argument argument) => new ArgumentSchema
    {
        Name = argument.Name,
        Type = argument.ValueType.Name,
        Description = argument.Description,
        Arity = argument.Arity,
    };
}
