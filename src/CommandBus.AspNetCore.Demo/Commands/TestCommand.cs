using CommandBus.AspNetCore.Demo.Infrastructure;
using System.CommandLine;

namespace CommandBus.AspNetCore.Demo.Commands;

public sealed class TestCommand : IRegisteredCommand
{
    private static readonly Option<string> _arg1 = new Option<string>("--arg1") { Description = "Argument 1", Arity = ArgumentArity.ZeroOrOne };
    private static readonly Option<int> _arg2 = new Option<int>("--arg2") { Description = "Argument 2", Arity = ArgumentArity.ZeroOrOne };

    public static Command Command => new Command("test", "Test command")
    {
        _arg1,
        _arg2
    };

    public Task<IResult> ExecuteAsync(ParseResult parseResult, CancellationToken cancellationToken)
    {
        string? arg1 = parseResult.GetValue(_arg1);
        int arg2 = parseResult.GetValue(_arg2);

        return Task.FromResult<IResult>(Results.Ok(new { arg1, arg2 }));
    }
}
