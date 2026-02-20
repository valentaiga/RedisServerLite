using AwesomeAssertions;
using RedisServerLite.Engine.RESP;

namespace RedisServerLite.Tests;

public class RespTests
{
    [Fact(Skip = "RESP unused for now")]
    public void DeserializeString()
    {
        // arrange
        const string args = @"+OK\r\n";
        
        // act
        var result = RedisSerializer.DeserializeAsString(args);

        // assert
        result.Value.Should().Be("OK");
    }
    
    // for future tests
    // [Theory]
    // [InlineData("""$-1\r\n""")]
    // [InlineData("""*1\r\n$4\r\nping\r\n”""")]
    // [InlineData("""*2\r\n$4\r\necho\r\n$11\r\nhello world\r\n”""")]
    // [InlineData("""*2\r\n$3\r\nget\r\n$3\r\nkey\r\n”""")]
    // [InlineData("""+OK\r\n""")]
    // [InlineData("""-Error message\r\n""")]
    // [InlineData("""$0\r\n\r\n""")]
    // [InlineData("""+hello world\r\n”""")]
    // public void Test1(string args)
    // {
    //     var span =  args.AsSpan();
    // }
}