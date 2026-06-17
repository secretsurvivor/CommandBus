using System.CommandLine;

namespace CommandBus.AspNetCore.Infrastructure;

/// <summary>
/// Internal service that holds the root command tree. Registered as a singleton
/// so the endpoints can access the fully-configured command hierarchy.
/// </summary>
internal interface ICommandBusService
{
    /// <summary>
    /// The root command containing all registered subcommands and groups.
    /// </summary>
    RootCommand Root { get; }
}
