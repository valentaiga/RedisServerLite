using System.Buffers;
using System.Text;

namespace RedisServerLite.Server.Extensions;

public static class SpanExtensions
{
    private static readonly MemoryPool<char> Pool = MemoryPool<char>.Shared;

    public static (IMemoryOwner<char> memory, int length) ToCharUtf8(this ReadOnlySpan<byte> byteSpan)
    {
        var encoding = Encoding.UTF8;
        var charCount = encoding.GetCharCount(byteSpan);
        var memory = Pool.Rent(charCount);
        try
        {
            var length = encoding.GetChars(byteSpan, memory.Memory.Span);
            return (memory, length);
        }
        catch
        {
            memory.Dispose();
            throw;
        }
    }
}