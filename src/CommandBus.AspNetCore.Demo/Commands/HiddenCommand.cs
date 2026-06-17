using CommandBus.AspNetCore.Demo.Infrastructure;
using System.CommandLine;

namespace CommandBus.AspNetCore.Demo.Commands;

public sealed class HiddenCommand : IRegisteredCommand
{
    private static readonly Option<bool> _arg1 = new Option<bool>("--flag") { Arity = ArgumentArity.ZeroOrOne };
    private static readonly Argument<int> _arg2 = new Argument<int>("required");

    public static Command Command
    {
        get
        {
            var command = new Command("hidden")
            {
                _arg1,
                _arg2,
            };

            return command;
        }
    }

    public Task<IResult> ExecuteAsync(ParseResult parseResult, CancellationToken cancellationToken)
    {
        if (parseResult.GetValue(_arg1))
        {
            return Task.FromResult(Results.Content("Hidden command WITH flag"));
        }

        return Task.FromResult(Results.Content("Hidden command WITHOUT flag"));
    }
}
