using Microsoft.AspNetCore.Http;

namespace CommandBus.AspNetCore.Infrastructure;

/// <summary>
/// Scoped context that carries the result from a command endpoint back
/// to the HTTP pipeline. This bridges the gap between System.CommandLine's
/// invocation model and ASP.NET Core's response handling.
/// </summary>
internal interface ICommandContext
{
    /// <summary>
    /// The result produced by the command endpoint, or <c>null</c> if the command
    /// didn't produce an explicit result (in which case we fall back to console output).
    /// </summary>
    IResult? Result { get; set; }
}
