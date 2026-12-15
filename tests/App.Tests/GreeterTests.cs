using App;
using Xunit;

public class GreeterTests
{
    [Fact]
    public void Greet_ReturnsJsonMessage()
    {
        Assert.Equal("{\"message\":\"Hello, World!\"}", Greeter.Greet("World"));
    }
}
