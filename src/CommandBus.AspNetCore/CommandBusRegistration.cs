using CommandBus.AspNetCore.Abstraction;
using CommandBus.AspNetCore.Infrastructure;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using System.CommandLine;

namespace CommandBus.AspNetCore;

/// <summary>
/// Entry point for setting up the command bus in an ASP.NET Core application.
/// Provides extension methods to register commands into DI and map the HTTP endpoints.
/// </summary>
public static class CommandBusRegistration
{
    /// <summary>
    /// Registers the command bus services and configures commands using the provided builder callback.
    /// Use this overload when you have a pre-configured <see cref="RootCommand"/> you want to build on top of.
    /// </summary>
    /// <param name="services">The service collection to register into.</param>
    /// <param name="rootCommand">The root command that all registered commands will be added under.</param>
    /// <param name="builder">A callback to configure commands and groups via <see cref="ICommandBusBuilder"/>.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddCommandBus(this IServiceCollection services, RootCommand rootCommand, Action<ICommandBusBuilder> builder)
    {
        services.AddHttpContextAccessor();
        services.AddScoped<ICommandContext, Context>();

        var builderInstance = new Builder(services, rootCommand);

        builder(builderInstance);

        services.AddSingleton<ICommandBusService>(new Service(rootCommand));

        return services;
    }

    /// <summary>
    /// Registers the command bus with a default empty root command.
    /// This is the most common overload — just pass in your builder callback and go.
    /// </summary>
    /// <param name="services">The service collection to register into.</param>
    /// <param name="builder">A callback to configure commands and groups via <see cref="ICommandBusBuilder"/>.</param>
    /// <returns>The service collection for chaining.</returns>
    public static IServiceCollection AddCommandBus(this IServiceCollection services, Action<ICommandBusBuilder> builder) => AddCommandBus(services, [], builder);

    /// <summary>
    /// Maps the command bus HTTP endpoints onto the given route builder. This sets up the
    /// execution and schema routes under the specified path prefix.
    /// </summary>
    /// <param name="endpoints">The endpoint route builder (usually from <c>app.MapGroup</c> or similar).</param>
    /// <param name="path">The base path for command bus endpoints. Defaults to "/commands".</param>
    /// <returns>An endpoint convention builder for further customization.</returns>
    public static IEndpointConventionBuilder MapCommandBus(this IEndpointRouteBuilder endpoints, string path = "/commands")
    {
        var registeredCommands = endpoints.ServiceProvider.GetRequiredService<IEnumerable<Register>>();
        var httpContextAccessor = endpoints.ServiceProvider.GetRequiredService<IHttpContextAccessor>();

        foreach (var (command, factory) in registeredCommands)
        {
            command.SetAction(async (parseResult, cancellationToken) => {
                var httpContext = httpContextAccessor.HttpContext!;
                var commandContext = httpContext.RequestServices.GetRequiredService<ICommandContext>();
                var commandEndpoint = factory(httpContext.RequestServices);

                var result = await commandEndpoint.ExecuteAsync(parseResult, cancellationToken);
                commandContext.Result = result;
            });
        }

        return endpoints.MapGroup(path).MapCommandEndpoints(endpoints.ServiceProvider);
    }

    private sealed class Builder(IServiceCollection services, Command parent) : ICommandBusBuilder
    {
        public ICommandBusBuilder AddCommand<TCommand>(Command command) where TCommand : class, ICommandEndpoint
        {
            services.TryAddTransient<TCommand>();
            services.AddSingleton(new Register
            {
                Command = command,
                Factory = sp => sp.GetRequiredService<TCommand>()
            });

            return AddGroup(command);
        }

        public ICommandBusBuilder AddGroup(Command command)
        {
            parent.Subcommands.Add(command);
            return new Builder(services, command);
        }
    }

    private sealed record Register
    {
        public required Command Command { get; init; }
        public required Func<IServiceProvider, ICommandEndpoint> Factory { get; init; }

        public void Deconstruct(out Command command, out Func<IServiceProvider, ICommandEndpoint> factory)
        {
            command = Command;
            factory = Factory;
        }
    }

    private sealed class Context : ICommandContext
    {
        public IResult? Result { get; set; }
    }

    private sealed class Service(RootCommand root) : ICommandBusService
    {
        public RootCommand Root => root;
    }
}
