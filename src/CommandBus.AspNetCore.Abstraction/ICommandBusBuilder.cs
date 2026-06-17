using System.CommandLine;

namespace CommandBus.AspNetCore.Abstraction;

/// <summary>
/// Fluent builder for registering commands and groups with the command bus.
/// You'll get an instance of this in the <c>AddCommandBus</c> configuration callback.
/// </summary>
public interface ICommandBusBuilder
{
    /// <summary>
    /// Registers a command and wires it up to the specified endpoint handler.
    /// The handler is resolved from DI each time the command is invoked.
    /// </summary>
    /// <typeparam name="TCommand">The endpoint type that handles this command's execution.</typeparam>
    /// <param name="command">The System.CommandLine command definition with its options/arguments set up.</param>
    /// <returns>A nested builder scoped to the registered command, so you can add subcommands underneath it.</returns>
    ICommandBusBuilder AddCommand<TCommand>(Command command) where TCommand : class, ICommandEndpoint;

    /// <summary>
    /// Adds a command group that acts as a container for subcommands, without any
    /// execution logic of its own. Useful for organizing commands under a shared prefix.
    /// </summary>
    /// <param name="command">The command to use as the group node.</param>
    /// <returns>A nested builder scoped to this group.</returns>
    ICommandBusBuilder AddGroup(Command command);
}
