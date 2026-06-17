using Microsoft.AspNetCore.Http;
using System.CommandLine;

namespace CommandBus.AspNetCore.Abstraction;

/// <summary>
/// Implement this interface to handle a specific command's execution.
/// Each command registered with <see cref="ICommandBusBuilder.AddCommand{TCommand}"/>
/// needs a corresponding endpoint that does the actual work.
/// </summary>
public interface ICommandEndpoint
{
    /// <summary>
    /// Called when the command is invoked. The parse result gives you access to all the
    /// parsed options and arguments that were provided in the request.
    /// </summary>
    /// <param name="parseResult">The fully parsed command line result with bound values.</param>
    /// <param name="cancellationToken">Cancellation token tied to the HTTP request lifetime.</param>
    /// <returns>An <see cref="IResult"/> that gets written back as the HTTP response.</returns>
    Task<IResult> ExecuteAsync(ParseResult parseResult, CancellationToken cancellationToken);
}
