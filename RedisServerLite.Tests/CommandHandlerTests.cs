using System.Buffers;
using AwesomeAssertions;
using RedisServerLite.Engine.Core;
using RedisServerLite.Tests.Utils;

namespace RedisServerLite.Tests;

public class CommandHandlerTests
{
    private readonly CommandHandler _commandHandler = new(TestsHelper.GetProcessors()); // todo vm: tweak DI instead

    [Fact]
    public void Echo()
    {
        // arrange
        const string text = "Hello World";
        var command = CreateCommand(text, CommandType.Echo);
        
        // act
        var result = _commandHandler.Process(command, CancellationToken.None);

        // arrange
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be(text);
    }

    [Fact]
    public void Ping()
    {
        // arrange
        var command = CreateCommand("", CommandType.Ping);

        // act
        var result = _commandHandler.Process(command, CancellationToken.None);

        // assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("PONG");
    }

    [Fact]
    public void Unknown()
    {
        // arrange
        const string text = "$ping";
        var command = CreateCommand(text, CommandType.Unknown);

        // act
        var result = _commandHandler.Process(command, CancellationToken.None);

        // assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be($"Unknown command '{text}'");
    }

    private static Command CreateCommand(string body, CommandType type)
    {
        var memoryOwner = MemoryPool<char>.Shared.Rent(body.Length);
        body.CopyTo(memoryOwner.Memory.Span);
        return new Command(memoryOwner, type, body);
    }
}