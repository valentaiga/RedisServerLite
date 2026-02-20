using RedisServerLite.Engine.Core;
using RedisServerLite.Engine.Core.CommandProcessor;
using RedisServerLite.Server.Extensions;

namespace RedisServerLite.Server;

public class WebSocketMessageHandler(CommandHandler commandHandler)
{
    private const char CommandDelimiter = ' ';

    public CommandHandleResult HandleMessage(ReadOnlySpan<byte> message, CancellationToken ct)
    {
        using var command = DeconstructMessage(message);
        return commandHandler.Process(command, ct);
    }

    private static Command DeconstructMessage(ReadOnlySpan<byte> message)
    {
        var (inputMemory, length) = message.ToCharUtf8();
        var inputSpan = inputMemory.Memory.Span[..length];

        var commandType = GetCommandType(inputSpan, out var commandDelimiterIndex);
        if (commandType is CommandType.Unknown)
            return new Command(inputMemory, commandType, inputSpan);

        // if command without arguments, delimiter might not be needed
        if (commandDelimiterIndex == -1)
            return new Command(inputMemory, commandType, ReadOnlySpan<char>.Empty);
        
        // spaces between command and arguments should be trimmed
        for (var argumentsStartIndex = commandDelimiterIndex + 1; argumentsStartIndex < inputSpan.Length; argumentsStartIndex++)
            if (inputSpan[argumentsStartIndex] != CommandDelimiter)
                return new Command(inputMemory, commandType, inputSpan[argumentsStartIndex..]);

        // if command has no arguments passing original input with empty arguments
        return new Command(inputMemory, commandType, ReadOnlySpan<char>.Empty);
    }

    private static CommandType GetCommandType(ReadOnlySpan<char> message, out int commandDelimiterIndex)
    {
        commandDelimiterIndex = message.IndexOf(CommandDelimiter);
        
        // simple commands without delimiter handling (aka ping)
        var commandSpan = commandDelimiterIndex == -1
            ? message
            : message[..commandDelimiterIndex];

        return Enum.TryParse<CommandType>(commandSpan, true, out var commandType)
            ? commandType
            : CommandType.Unknown;
    }
}
