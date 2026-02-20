namespace RedisServerLite.Engine.Core.CommandProcessor;

public readonly ref struct CommandHandleResult(bool isSuccess, string message)
{
    public bool IsSuccess { get; } = isSuccess;
    public string Message { get; } = message;
}