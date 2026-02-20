using System.Text;

namespace RedisServerLite.Tests.Utils;

public static class SpanExtensions
{
    public static Span<byte> FromUtf8ToByteSpan(this string text) => Encoding.UTF8.GetBytes(text);
}