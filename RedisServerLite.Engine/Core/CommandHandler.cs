using System.Collections.Frozen;
using RedisServerLite.Engine.Core.CommandProcessor;

namespace RedisServerLite.Engine.Core;

public class CommandHandler
{
    private readonly FrozenDictionary<CommandType, ICommandProcessor> _handlers;
    
    public CommandHandler(IEnumerable<ICommandProcessor> handlers)
    {
        _handlers = handlers.ToFrozenDictionary(x => x.Type);
    }

    public CommandHandleResult Process(Command command, CancellationToken ct) => _handlers[command.Type].Handle(command, ct);
}