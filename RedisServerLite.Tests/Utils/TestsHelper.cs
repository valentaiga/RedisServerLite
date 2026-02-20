using RedisServerLite.Engine.Core.CommandProcessor;
using RedisServerLite.Engine.Core.CommandProcessor.Processors;

namespace RedisServerLite.Tests.Utils;

public static class TestsHelper
{
    public static IEnumerable<ICommandProcessor> GetProcessors() =>
    [
        new UnknownCommandProcessor(),
        new EchoCommandProcessor(),
        new PingCommandProcessor(),
    ];
}