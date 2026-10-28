
using MarketMind.Domain.TechnicalAnalysis.Enums;
using MarketMind.Domain.TechnicalAnalysis.Results;

namespace Tests;

public class TrendAnalysisResultTests
{
    [Fact]
    public void Constructor_WhenAssetIdIsEmpty_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new TrendAnalysisResult(
                Guid.Empty,
                TrendDirection.Bullish,
                110m,
                105m,
                100m,
                new DateTime(2026, 1, 30)));
    }

    [Fact]
    public void Constructor_WhenDirectionIsInvalid_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new TrendAnalysisResult(
                Guid.NewGuid(),
                (TrendDirection)999,
                110m,
                105m,
                100m,
                new DateTime(2026, 1, 30)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WhenEma20IsNotPositive_ThrowsArgumentOutOfRangeException(
        decimal ema20)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new TrendAnalysisResult(
                Guid.NewGuid(),
                TrendDirection.Bullish,
                ema20,
                105m,
                100m,
                new DateTime(2026, 1, 30)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WhenEma50IsNotPositive_ThrowsArgumentOutOfRangeException(
        decimal ema50)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new TrendAnalysisResult(
                Guid.NewGuid(),
                TrendDirection.Bullish,
                110m,
                ema50,
                100m,
                new DateTime(2026, 1, 30)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WhenEma200IsNotPositive_ThrowsArgumentOutOfRangeException(
        decimal ema200)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new TrendAnalysisResult(
                Guid.NewGuid(),
                TrendDirection.Bullish,
                110m,
                105m,
                ema200,
                new DateTime(2026, 1, 30)));
    }

    [Fact]
    public void Constructor_WhenTimestampIsDefault_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() =>
            new TrendAnalysisResult(
                Guid.NewGuid(),
                TrendDirection.Bullish,
                110m,
                105m,
                100m,
                default));
    }
}
