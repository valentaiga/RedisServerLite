namespace RedisServerLite.Server;

public class ServerOptions
{
    public ushort ListeningPort { get; set; }
    public int MessageBufferSize { get; set; } = 1024;
}