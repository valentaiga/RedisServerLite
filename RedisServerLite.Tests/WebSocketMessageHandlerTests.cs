using AwesomeAssertions;
using RedisServerLite.Server;
using RedisServerLite.Tests.Utils;

namespace RedisServerLite.Tests;

public class WebSocketMessageHandlerTests
{
    private readonly WebSocketMessageHandler _handler = new(new(TestsHelper.GetProcessors()));

    [Theory]
    [InlineData("ping")]
    [InlineData("PING")]
    [InlineData("PinG               ")]
    public void Ping(string input)
    {
        // arrange
        var inputBytes = input.FromUtf8ToByteSpan();

        // act
        var result = _handler.HandleMessage(inputBytes, CancellationToken.None);

        // assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be("PONG");
    }

    [Theory]
    [InlineData("echo very long text 000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000")]
    [InlineData("echo hi!")]
    public void Echo_Success(string input)
    {
        // arrange
        var inputBytes = input.FromUtf8ToByteSpan();
        var expectedMessage = input[5..];

        // act
        var result = _handler.HandleMessage(inputBytes, CancellationToken.None);

        // assert
        result.IsSuccess.Should().BeTrue();
        result.Message.Should().Be(expectedMessage);
    }
    
    [Theory]
    [InlineData("echo      ")]
    [InlineData("echo ")]
    [InlineData("echo")]
    public void Echo_Error(string input)
    {
        // arrange
        var inputBytes = input.FromUtf8ToByteSpan();
        const string expectedMessage = "Wrong number of arguments for 'echo' command";

        // act
        var result = _handler.HandleMessage(inputBytes, CancellationToken.None);

        // assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be(expectedMessage);
    }

    [Theory]
    [InlineData("hi")]
    [InlineData("say hi")]
    [InlineData("play Vadim - superstar")]
    public void UnknownCommand_Error(string input)
    {
        // arrange
        var inputBytes = input.FromUtf8ToByteSpan();
        var expectedMessage = $"Unknown command '{input}'";

        // act
        var result = _handler.HandleMessage(inputBytes, CancellationToken.None);

        // assert
        result.IsSuccess.Should().BeFalse();
        result.Message.Should().Be(expectedMessage);
    }
}