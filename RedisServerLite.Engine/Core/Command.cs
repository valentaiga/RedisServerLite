using System.Buffers;

namespace RedisServerLite.Engine.Core;

public readonly ref struct Command(IMemoryOwner<char> inputMemoryOwner, CommandType type, ReadOnlySpan<char> arguments)
    : IDisposable
{
    public CommandType Type { get; } = type;
    public ReadOnlySpan<char> Arguments { get; } = arguments;

    public void Dispose()
    {
        inputMemoryOwner.Dispose();
    }
}