using FluentAssertions;

namespace SentenceShortener.Tests;

[TestClass]
public sealed class SentenceShortenerTests
{
    [TestMethod]
    public void When_Shortener_Given_MainTestCase_Succeeds()
    {
        Shortener shortener = new();

        var result = shortener.Shorten("smooth");
        
        result.Should().Be("s3h");
    }
    
    [TestMethod]
    public void When_Shortener_Given_LeadingWhiteSpace_Succeed()
    {
        Shortener shortener = new();
        
        string result = shortener.Shorten(" Words");
        
        result.Should().Be(" W3s");
    }
    
    [TestMethod]
    public void When_Shortener_Given_TrailingWhiteSpace_Succeed()
    {
        Shortener shortener = new();
        
        string result = shortener.Shorten("test ");
        
        result.Should().Be("t2t ");
    }
    
    [TestMethod]
    [DynamicData(nameof(SentenceShortenerTestsData.Data), typeof(SentenceShortenerTestsData), DynamicDataSourceType.Method)]
    public void When_Shortener_Given_TestCases_Should_MatchExpected(
        string description,
        string input,
        string expected)
    {
        Shortener shortener = new();
        
        string result = shortener.Shorten(input);
        
        result.Should().Be(expected);
    }
}