using PalindromeFunction;
using Xunit;

public class PalindromeServiceTests
{
    [Fact]
    public void ShouldReturnTrueForPalindrome()
    {
        var service = new PalindromeService();
        Assert.True(service.IsPalindrome("arara"));
    }

    [Fact]
    public void ShouldReturnFalseForNonPalindrome()
    {
        var service = new PalindromeService();
        Assert.False(service.IsPalindrome("cachorro"));
    }

    [Fact]
    public void ShouldReturnFalseForShortStringOrNull()
    {
        var service = new PalindromeService();
        Assert.False(service.IsPalindrome(""));
        Assert.False(service.IsPalindrome("aa"));
    }
}