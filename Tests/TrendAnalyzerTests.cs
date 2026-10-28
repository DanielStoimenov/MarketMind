using MarketMind.Agents.MarketIntelligence;
using MarketMind.Domain.TechnicalAnalysis.Enums;
using MarketMind.Domain.TechnicalAnalysis.Results;
using MarketMind.Domain.TechnicalAnalysis.Indicators;

namespace Tests;

public class TrendAnalyzerTests
{
    private readonly TrendAnalyzer _analyzer = new();

    [Fact]
    public void Analyze_WhenEma20AboveEma50AndEma50AboveEma200_ReturnsBullish()
    {
        // Arrange
        Guid assetId = Guid.NewGuid();
        DateTime timestamp = new(2026, 1, 30);

        EmaResult ema20 = new(assetId, 20, 110m, timestamp);
        EmaResult ema50 = new(assetId, 50, 105m, timestamp);
        EmaResult ema200 = new(assetId, 200, 100m, timestamp);

        // Act
        TrendAnalysisResult result = _analyzer.Analyze(
            ema20, ema50, ema200);

        // Assert
        Assert.Equal(assetId, result.AssetId);
        Assert.Equal(TrendDirection.Bullish, result.Direction);
        Assert.Equal(ema20.Value, result.Ema20);
        Assert.Equal(ema50.Value, result.Ema50);
        Assert.Equal(ema200.Value, result.Ema200);
        Assert.Equal(timestamp, result.Timestamp);
    }

    [Fact]
    public void Analyze_WhenEma20BelowEma50AndEma50BelowEma200_ReturnsBearish()
    {
        // Arrange
        Guid assetId = Guid.NewGuid();
        DateTime timestamp = new(2026, 1, 30);

        EmaResult ema20 = new(assetId, 20, 90m, timestamp);
        EmaResult ema50 = new(assetId, 50, 95m, timestamp);
        EmaResult ema200 = new(assetId, 200, 100m, timestamp);

        // Act
        TrendAnalysisResult result = _analyzer.Analyze(
            ema20, ema50, ema200);

        // Assert
        Assert.Equal(assetId, result.AssetId);
        Assert.Equal(TrendDirection.Bearish, result.Direction);
        Assert.Equal(ema20.Value, result.Ema20);
        Assert.Equal(ema50.Value, result.Ema50);
        Assert.Equal(ema200.Value, result.Ema200);
        Assert.Equal(timestamp, result.Timestamp);
    }

    [Fact]
    public void Analyze_WhenEmaValuesAreNotInOrder_ReturnsNeutral()
    {
        // Arrange
        Guid assetId = Guid.NewGuid();
        DateTime timestamp = new(2026, 1, 30);

        EmaResult ema20 = new(assetId, 20, 105, timestamp);
        EmaResult ema50 = new(assetId, 50, 100, timestamp);
        EmaResult ema200 = new(assetId, 200, 110m, timestamp);

        // Act
        TrendAnalysisResult result = _analyzer.Analyze(
            ema20, ema50, ema200);

        // Assert
        Assert.Equal(assetId, result.AssetId);
        Assert.Equal(TrendDirection.Neutral, result.Direction);
        Assert.Equal(ema20.Value, result.Ema20);
        Assert.Equal(ema50.Value, result.Ema50);
        Assert.Equal(ema200.Value, result.Ema200);
        Assert.Equal(timestamp, result.Timestamp);
    }

    [Fact]
    public void Analyze_WhenEmaValuesAreEqual_ReturnsNeutral()
    {
        // Arrange
        Guid assetId = Guid.NewGuid();
        DateTime timestamp = new(2026, 1, 30);

        EmaResult ema20 = new(assetId, 20, 100, timestamp);
        EmaResult ema50 = new(assetId, 50, 100, timestamp);
        EmaResult ema200 = new(assetId, 200, 100m, timestamp);

        // Act
        TrendAnalysisResult result = _analyzer.Analyze(
            ema20, ema50, ema200);

        // Assert
        Assert.Equal(assetId, result.AssetId);
        Assert.Equal(TrendDirection.Neutral, result.Direction);
        Assert.Equal(ema20.Value, result.Ema20);
        Assert.Equal(ema50.Value, result.Ema50);
        Assert.Equal(ema200.Value, result.Ema200);
        Assert.Equal(timestamp, result.Timestamp);
    }

    [Fact]
    public void Analyze_WhenEma20HasIncorrectPeriod_ThrowsArgumentException()
    {
        // Arrange
        Guid assetId = Guid.NewGuid();
        DateTime timestamp = new(2026, 1, 30);

        EmaResult ema20 = new(assetId, 10, 110m, timestamp);
        EmaResult ema50 = new(assetId, 50, 105m, timestamp);
        EmaResult ema200 = new(assetId, 200, 100m, timestamp);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _analyzer.Analyze(ema20, ema50, ema200));
    }

    [Fact]
    public void Analyze_WhenEmaResultsBelongToDifferentAssets_ThrowsArgumentException()
    {
        // Arrange
        DateTime timestamp = new(2026, 1, 30);

        EmaResult ema20 = new(Guid.NewGuid(), 20, 110m, timestamp);
        EmaResult ema50 = new(ema20.AssetId, 50, 105m, timestamp);
        EmaResult ema200 = new(Guid.NewGuid(), 200, 100m, timestamp);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _analyzer.Analyze(ema20, ema50, ema200));
    }

    [Fact]
    public void Analyze_WhenEmaResultsHaveDifferentTimestamps_ThrowsArgumentException()
    {
        // Arrange
        Guid assetId = Guid.NewGuid();

        EmaResult ema20 = new(assetId, 20, 110m, new DateTime(2026, 1, 30));
        EmaResult ema50 = new(assetId, 50, 105m, new DateTime(2026, 1, 29));
        EmaResult ema200 = new(assetId, 200, 100m, new DateTime(2026, 1, 30));

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            _analyzer.Analyze(ema20, ema50, ema200));
    }

    [Fact]
    public void Analyze_WhenEma50HasIncorrectPeriod_ThrowsArgumentException()
    {
        // Arrange
        Guid assetId = Guid.NewGuid();
        DateTime timestamp = new(2026, 1, 30);

        EmaResult ema20 = new(assetId, 20, 110m, timestamp);
        EmaResult ema50 = new(assetId, 20, 105m, timestamp);
        EmaResult ema200 = new(assetId, 200, 100m, timestamp);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _analyzer.Analyze(ema20, ema50, ema200));
    }

    [Fact]
    public void Analyze_WhenEma200HasIncorrectPeriod_ThrowsArgumentException()
    {
        // Arrange
        Guid assetId = Guid.NewGuid();
        DateTime timestamp = new(2026, 1, 30);

        EmaResult ema20 = new(assetId, 20, 110m, timestamp);
        EmaResult ema50 = new(assetId, 50, 105m, timestamp);
        EmaResult ema200 = new(assetId, 100, 100m, timestamp);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _analyzer.Analyze(ema20, ema50, ema200));
    }

    [Fact]
    public void Analyze_WhenEma20IsNull_ThrowsArgumentNullException()
    {
        // Arrange
        Guid assetId = Guid.NewGuid();
        DateTime timestamp = new(2026, 1, 30);

        EmaResult ema50 = new(assetId, 50, 105m, timestamp);
        EmaResult ema200 = new(assetId, 200, 100m, timestamp);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            _analyzer.Analyze(null!, ema50, ema200));
    }

    [Fact]
    public void Analyze_WhenEma50IsNull_ThrowsArgumentNullException()
    {
        // Arrange
        Guid assetId = Guid.NewGuid();
        DateTime timestamp = new(2026, 1, 30);

        EmaResult ema20 = new(assetId, 20, 110m, timestamp);
        EmaResult ema200 = new(assetId, 200, 100m, timestamp);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            _analyzer.Analyze(ema20, null!, ema200));
    }

    [Fact]
    public void Analyze_WhenEma200IsNull_ThrowsArgumentNullException()
    {
        // Arrange
        Guid assetId = Guid.NewGuid();
        DateTime timestamp = new(2026, 1, 30);

        EmaResult ema20 = new(assetId, 20, 110m, timestamp);
        EmaResult ema50 = new(assetId, 50, 105m, timestamp);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            _analyzer.Analyze(ema20, ema50, null!));
    }
}