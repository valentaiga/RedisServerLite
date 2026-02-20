namespace RedisServerLite.Engine.Core.CommandProcessor;

public interface ICommandProcessor
{
    CommandType Type { get; }

    CommandHandleResult Handle(Command command, CancellationToken ct);
}