namespace IPS.Tests;

public class UnitTest1
{
    [Fact]
    public void TwoPlusTwo_ShouldBeFour()
    {

        var a = 2;
        var b = 2;
        
        var result = a + b;
        Assert.Equal(4, result);
    }
}
