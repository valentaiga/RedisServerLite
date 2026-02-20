namespace RedisServerLite.Engine.Core.CommandProcessor.Processors;

public class EchoCommandProcessor : ICommandProcessor
{
    public CommandType Type => CommandType.Echo;

    public CommandHandleResult Handle(Command command, CancellationToken ct)
    {
        if (command.Arguments.IsEmpty)
            return new CommandHandleResult(false, "Wrong number of arguments for 'echo' command");

        return new CommandHandleResult(true, command.Arguments.ToString());
    }
}