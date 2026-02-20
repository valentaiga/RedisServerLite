namespace RedisServerLite.Engine.Core.CommandProcessor.Processors;

public class PingCommandProcessor : ICommandProcessor
{
    public CommandType Type => CommandType.Ping;

    public CommandHandleResult Handle(Command command, CancellationToken ct) =>
        new(true, "PONG");
}