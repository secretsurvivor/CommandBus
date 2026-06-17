using CommandBus.AspNetCore.Abstraction;
using System.CommandLine;

namespace CommandBus.AspNetCore.Demo.Infrastructure;

public interface IRegisteredCommand : ICommandEndpoint
{
    abstract static Command Command { get; }
}

public static class RegisteredCommandExtensions
{
    public static ICommandBusBuilder AddCommand<TCommand>(this ICommandBusBuilder builder) where TCommand : class, IRegisteredCommand => builder.AddCommand<TCommand>(TCommand.Command);
}
