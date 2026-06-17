using CommandBus.Abstractions.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System.CommandLine;
using System.Text.Json;

namespace CommandBus.AspNetCore.Infrastructure;

/// <summary>
/// Wires up the minimal API endpoints that expose the command bus over HTTP.
/// Three routes get registered: JSON execution, shell-style execution, and the schema endpoint.
/// </summary>
internal static class CommandEndpoints
{
    /// <summary>
    /// Maps the command bus endpoints onto the given route group. This sets up POST /,
    /// POST /shell, and GET /schema with proper metadata for OpenAPI.
    /// </summary>
    public static IEndpointConventionBuilder MapCommandEndpoints(this RouteGroupBuilder group, IServiceProvider serviceProvider)
    {
        var commandBusService = serviceProvider.GetRequiredService<ICommandBusService>();
        var schema = commandBusService.Root.BuildSchema();

        group.MapPost("/", JsonEndpoint)
            .WithName("ExecuteCommand")
            .WithSummary("Executes a command using a structured JSON request.")
            .WithDescription("Resolves the command by name and binds the given arguments/flags to its options, then executes it.")
            .Accepts<CommandBusRequest>("application/json")
            .Produces<object>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

        group.MapPost("/shell", ShellEndpoint)
            .WithName("ExecuteShellCommand")
            .WithSummary("Executes a command using raw CLI-style syntax.")
            .WithDescription("Accepts a plain-text body containing a command line (e.g. 'remote add origin https://... --force') and parses/executes it exactly as a CLI would.")
            .Accepts<string>("text/plain")
            .Produces<object>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound);

        string schemaJson = JsonSerializer.Serialize(schema, JsonSerializerOptions.Web);

        group.MapGet("/schema", () => Results.Content(schemaJson, "application/json"))
            .WithName("GetCommandSchema")
            .WithSummary("Returns the full command tree schema.")
            .WithDescription("Describes every registered command, its subcommands, options, and arguments, including types and required-ness.")
            .Produces<CommandSchema>(StatusCodes.Status200OK);

        return group
            .WithDisplayName("Command Bus")
            .WithTags("Commands")
            .WithDescription("Endpoints for executing registered commands via JSON or shell-style syntax.");
    }

    static async Task<IResult> JsonEndpoint(CommandBusRequest request, [AsParameters] CommandResources resources, CancellationToken cancellationToken)
    {
        if (request is null)
        {
            return Results.BadRequest("Request body is empty.");
        }

        var parseResult = resources.Service.Root.Parse([.. BuildArguments(request)]);

        return await ExecuteCommandAsync(parseResult, resources.Context, cancellationToken) ?? Results.NoContent();

        static IEnumerable<string> BuildArguments(CommandBusRequest request)
        {
            foreach (string segment in request.Command.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                yield return segment;
            }

            foreach (var (argument, value) in request.Arguments)
            {
                if (!string.IsNullOrWhiteSpace(argument))
                {
                    yield return argument;
                }

                if (!string.IsNullOrWhiteSpace(value))
                {
                    yield return value;
                }
            }

            foreach (string flag in request.Flags)
            {
                if (!string.IsNullOrWhiteSpace(flag))
                {
                    yield return flag;
                }
            }
        }
    }

    static async Task<IResult> ShellEndpoint(HttpContext httpContext, [AsParameters] CommandResources resources, CancellationToken cancellationToken)
    {
        string request = await ReadRequestBody(httpContext.Request, cancellationToken);

        if (string.IsNullOrWhiteSpace(request))
        {
            return Results.BadRequest("Request body is empty.");
        }

        var parseResult = resources.Service.Root.Parse(request);

        return await ExecuteCommandAsync(parseResult, resources.Context, cancellationToken) ?? Results.NoContent();

        static async Task<string> ReadRequestBody(HttpRequest request, CancellationToken cancellationToken)
        {
            using var reader = new StreamReader(request.Body);
            return await reader.ReadToEndAsync(cancellationToken);
        }
    }

    static async Task<IResult?> ExecuteCommandAsync(ParseResult parseResult, ICommandContext commandContext, CancellationToken cancellationToken)
    {
        if (parseResult.Errors.Count > 0)
        {
            return Results.BadRequest(parseResult.Errors.Select(e => e.Message));
        }

        var output = new StringWriter();
        var config = new InvocationConfiguration
        {
            EnableDefaultExceptionHandler = false,
            Output = output,
            Error = output,
            ProcessTerminationTimeout = null,
        };

        await parseResult.InvokeAsync(config, cancellationToken);

        if (commandContext.Result is null && output.GetStringBuilder().Length > 0)
        {
            return Results.Content(output.ToString());
        }

        return commandContext.Result;
    }

    sealed class CommandResources
    {
        [FromServices]
        public required ICommandBusService Service { get; init; }

        [FromServices]
        public required ICommandContext Context { get; init; }
    }
}
