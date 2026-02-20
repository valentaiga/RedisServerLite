namespace RedisServerLite.Engine.RESP;

public static class RedisSerializer
{
    public static RedisValue<string> DeserializeAsString(ReadOnlySpan<char> args) => new(args.GetContentPart().ToString());

    private static ReadOnlySpan<char> GetContentPart(this ReadOnlySpan<char> args) => args[1..^4];
    
    private static DataType DetermineDataType(ReadOnlySpan<char> args) =>
        args[0] switch
        {
            '+' => DataType.SimpleString,
            '-' => DataType.Error,
            ':' => DataType.Integer,
            '$' => DataType.BulkString,
            '*' => DataType.Array,
            _ => throw new InvalidOperationException("First byte cannot be determined as a redis type.")
        };
}

public readonly ref struct RedisValue<T>(T? value)
{
    public T? Value { get; } = value;
}
