using System.Buffers;
using System.Net.Sockets;
using System.Net.WebSockets;

namespace RedisServerLite.Server;

public class WebSocketConnectionHandler : IDisposable
{
    private readonly WebSocketMessageHandler _messageHandler;
    private readonly ServerOptions _options;
    private readonly TcpListener _listener;
    private readonly MemoryPool<byte> _memoryPool = MemoryPool<byte>.Shared;

    private CancellationTokenSource? _runningCts;
    private Task? _runningTask;

    public WebSocketConnectionHandler(WebSocketMessageHandler messageHandler, ServerOptions options)
    {
        _messageHandler = messageHandler;
        _options = options;
        _listener = TcpListener.Create(_options.ListeningPort);
    }

    public async Task StartAsync(CancellationToken ct)
    {
        if (Interlocked.CompareExchange(ref _runningCts, CancellationTokenSource.CreateLinkedTokenSource(ct), null) != null)
            throw new InvalidOperationException("Already running.");

        try
        {
            _listener.Start();

            _runningTask = Task.Run(() => HandleSocketLoop(_listener, _runningCts.Token), _runningCts.Token);
        }
        catch (Exception exc)
        {
            Console.WriteLine(exc);
            throw;
        }
    }

    private async Task HandleSocketLoop(TcpListener listener, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var socket = await listener.AcceptTcpClientAsync(ct);
            _ = Task.Run(() => HandleSocketAsync(socket, ct), ct);
        }
    }

    private async Task HandleSocketAsync(TcpClient client, CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested)
            {
                using var buffer = _memoryPool.Rent(_options.MessageBufferSize);
                var received = await client.Client.ReceiveAsync(buffer.Memory, ct);
                var message = buffer.Memory[..received];
                _messageHandler.HandleMessage(message.Span, ct);
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception exc)
        {
            Console.WriteLine(exc);
        }
        finally
        {
            client.Dispose();
        }
    }

    public async Task StopAsync()
    {
        if (_runningCts is null)
            return;

        await _runningCts.CancelAsync();
        _runningCts.Dispose();
        _runningCts = null;
        _runningTask = null;
    }

    public void Dispose()
    {
        _listener.Dispose();
        GC.SuppressFinalize(this);
    }
}