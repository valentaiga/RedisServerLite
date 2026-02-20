namespace RedisServerLite.Engine.Core.CommandProcessor.Processors;

public class UnknownCommandProcessor : ICommandProcessor
{
    public CommandType Type => CommandType.Unknown;

    public CommandHandleResult Handle(Command command, CancellationToken ct) =>
        new(false, $"Unknown command '{command.Arguments}'");
}