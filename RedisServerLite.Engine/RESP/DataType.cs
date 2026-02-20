namespace RedisServerLite.Engine.RESP;

public enum DataType : byte
{
    SimpleString,
    Error,
    Integer,
    BulkString,
    Array,
}