using MarketMind.Agents.MarketIntelligence;
using MarketMind.Domain.MarketData;
using MarketMind.Domain.MarketData.Enums;
using MarketMind.Domain.TechnicalAnalysis.Enums;

namespace Tests;

public class MarketStructureIntegrationTests
{
    [Fact]
    public void Analyze_WhenBullishMarketStructureExists_ReturnsBullishResult()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var startDate = new DateTime(2026, 1, 1);

        var candles = new List<Candle>
        {
            CreateCandle(assetId, startDate, 1, 10, 12, 9, 11),
            CreateCandle(assetId, startDate, 2, 11, 15, 10, 14),
            CreateCandle(assetId, startDate, 3, 12, 16, 11, 12),
            CreateCandle(assetId, startDate, 4, 12, 14, 10, 13),
            CreateCandle(assetId, startDate, 5, 11, 12, 8, 9),
            CreateCandle(assetId, startDate, 6, 9, 13, 9, 12),
            CreateCandle(assetId, startDate, 7, 12, 18, 11, 17),
            CreateCandle(assetId, startDate, 8, 15, 16, 12, 13),
            CreateCandle(assetId, startDate, 9, 13, 15, 11, 14),
            CreateCandle(assetId, startDate, 10, 14, 14, 10, 11),
            CreateCandle(assetId, startDate, 11, 11, 15, 11, 14),
            CreateCandle(assetId, startDate, 12, 14, 17, 12, 16),
            CreateCandle(assetId, startDate, 13, 16, 16, 13, 15)
        };

        var detector = new SwingPointDetector();
        var analyzer = new MarketStructureAnalyzer();

        // Act
        var swingPoints = detector.Detect(candles);
        var result = analyzer.Analyze(swingPoints);

        // Assert
        Assert.Equal(TrendDirection.Bullish, result.Direction);
        Assert.Equal(assetId, result.AssetId);
        Assert.Equal(16m, result.PreviousHigh.Price);
        Assert.Equal(18m, result.LatestHigh.Price);
        Assert.Equal(8m, result.PreviousLow.Price);
        Assert.Equal(10m, result.LatestLow.Price);
    }

    [Fact]
    public void Analyze_WhenBearishMarketStructureExists_ReturnsBearishResult()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var startDate = new DateTime(2026, 1, 1);

        var candles = new List<Candle>
        {
            CreateCandle(assetId, startDate, 1, 14, 15, 12, 14),
            CreateCandle(assetId, startDate, 2, 15, 16, 11, 15),
            CreateCandle(assetId, startDate, 3, 17, 18, 12, 17),
            CreateCandle(assetId, startDate, 4, 18, 20, 13, 19),
            CreateCandle(assetId, startDate, 5, 16, 17, 12, 13),
            CreateCandle(assetId, startDate, 6, 13, 15, 10, 11),
            CreateCandle(assetId, startDate, 7, 12, 14, 11, 13),
            CreateCandle(assetId, startDate, 8, 14, 15, 12, 14),
            CreateCandle(assetId, startDate, 9, 15, 16, 13, 15),
            CreateCandle(assetId, startDate, 10, 13, 14, 12, 13),
            CreateCandle(assetId, startDate, 11, 12, 13, 6, 7),
            CreateCandle(assetId, startDate, 12, 8, 14, 8, 13),
            CreateCandle(assetId, startDate, 13, 13, 15, 9, 14)
        };

        var detector = new SwingPointDetector();
        var analyzer = new MarketStructureAnalyzer();

        // Act
        var swingPoints = detector.Detect(candles);
        var result = analyzer.Analyze(swingPoints);

        // Assert
        Assert.Equal(TrendDirection.Bearish, result.Direction);
        Assert.Equal(assetId, result.AssetId);
        Assert.Equal(20m, result.PreviousHigh.Price);
        Assert.Equal(16m, result.LatestHigh.Price);
        Assert.Equal(10m, result.PreviousLow.Price);
        Assert.Equal(6m, result.LatestLow.Price);
    }

    [Fact]
    public void Analyze_WhenNeutralMarketStructureExists_ReturnsNeutralResult()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var startDate = new DateTime(2026, 1, 1);

        var candles = new List<Candle>
        {
        CreateCandle(assetId, startDate, 1, 10, 11, 9, 10),
        CreateCandle(assetId, startDate, 2, 11, 12, 8, 11),
        CreateCandle(assetId, startDate, 3, 12, 15, 9, 14),
        CreateCandle(assetId, startDate, 4, 14, 14, 10, 13),
        CreateCandle(assetId, startDate, 5, 13, 13, 7, 8),
        CreateCandle(assetId, startDate, 6, 8, 12, 8, 11),
        CreateCandle(assetId, startDate, 7, 11, 17, 9, 16),
        CreateCandle(assetId, startDate, 8, 16, 16, 10, 12),
        CreateCandle(assetId, startDate, 9, 12, 15, 8, 9),
        CreateCandle(assetId, startDate, 10, 9, 14, 6, 7),
        CreateCandle(assetId, startDate, 11, 7, 13, 7, 12),
        CreateCandle(assetId, startDate, 12, 12, 16, 8, 15),
        CreateCandle(assetId, startDate, 13, 15, 15, 9, 14)
        };

        var detector = new SwingPointDetector();
        var analyzer = new MarketStructureAnalyzer();

        // Act
        var swingPoints = detector.Detect(candles);
        var result = analyzer.Analyze(swingPoints);

        // Assert
        Assert.Equal(TrendDirection.Neutral, result.Direction);
        Assert.Equal(assetId, result.AssetId);
        Assert.Equal(15m, result.PreviousHigh.Price);
        Assert.Equal(17m, result.LatestHigh.Price);
        Assert.Equal(7m, result.PreviousLow.Price);
        Assert.Equal(6m, result.LatestLow.Price);
    }

    private static Candle CreateCandle(
        Guid assetId,
        DateTime startDate,
        int day,
        decimal open,
        decimal high,
        decimal low,
        decimal close)
    {
        return new Candle(
            assetId,
            Timeframe.OneDay,
            open,
            high,
            low,
            close,
            1000,
            startDate.AddDays(day));
    }
}