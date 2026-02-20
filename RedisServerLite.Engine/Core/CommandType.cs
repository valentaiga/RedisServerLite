namespace RedisServerLite.Engine.Core;

public enum CommandType
{
    Unknown, // used for handling unknown commands
    Ping,
    Echo,
}