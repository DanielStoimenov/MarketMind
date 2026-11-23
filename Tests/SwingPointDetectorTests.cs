using MarketMind.Agents.MarketIntelligence;
using MarketMind.Domain.MarketData;
using MarketMind.Domain.MarketData.Enums;

namespace Tests;

public class SwingPointDetectorTests
{
    private static readonly Guid AssetId = Guid.NewGuid();
    private static readonly DateTime StartDate = new(2026, 1, 1);

    [Fact]
    public void Detect_WhenSwingHighExists_ReturnsSwingHigh()
    {
        var candles = new List<Candle>
        {
            CreateCandle(10, 12, 9, 11, 0),
            CreateCandle(11, 13, 10, 12, 1),
            CreateCandle(12, 15, 11, 14, 2),
            CreateCandle(13, 14, 10, 12, 3),
            CreateCandle(11, 12, 9, 10, 4)
        };

        var detector = new SwingPointDetector();

        var result = detector.Detect(candles);

        var swingPoint = Assert.Single(result);

        Assert.Equal(SwingPointType.High, swingPoint.Type);
        Assert.Equal(15m, swingPoint.Price);
        Assert.Equal(StartDate.AddDays(2), swingPoint.Timestamp);
        Assert.Equal(AssetId, swingPoint.AssetId);
        Assert.Equal(Timeframe.OneDay, swingPoint.Timeframe);
    }

    [Fact]
    public void Detect_WhenLessThanFiveCandles_ReturnsEmptyList()
    {
        var candles = new List<Candle>
        {
        CreateCandle(10, 12, 9, 11, 0),
        CreateCandle(11, 13, 10, 12, 1),
        CreateCandle(12, 15, 11, 14, 2),
        CreateCandle(13, 14, 10, 12, 3)
        };

        var detector = new SwingPointDetector();

        var result = detector.Detect(candles);

        Assert.Empty(result);
    }

    [Fact]
    public void Detect_WhenSwingLowExists_ReturnsSwingLow()
    {
        var candles = new List<Candle>
        {
        CreateCandle(14, 15, 12, 13, 0),
        CreateCandle(13, 14, 11, 12, 1),
        CreateCandle(12, 13, 8, 9, 2),
        CreateCandle(10, 12, 9, 11, 3),
        CreateCandle(11, 13, 10, 12, 4)
        };

        var detector = new SwingPointDetector();

        var result = detector.Detect(candles);

        var swingPoint = Assert.Single(result);

        Assert.Equal(SwingPointType.Low, swingPoint.Type);
        Assert.Equal(8m, swingPoint.Price);
        Assert.Equal(StartDate.AddDays(2), swingPoint.Timestamp);
        Assert.Equal(AssetId, swingPoint.AssetId);
        Assert.Equal(Timeframe.OneDay, swingPoint.Timeframe);
    }

    [Fact]
    public void Detect_WhenCandleIsBothSwingHighAndLow_SkipsIt()
    {
        var candles = new List<Candle>
        {
        CreateCandle(10, 12, 9, 11, 0),
        CreateCandle(11, 13, 8, 12, 1),
        CreateCandle(12, 20, 5, 14, 2),
        CreateCandle(13, 14, 7, 12, 3),
        CreateCandle(11, 12, 8, 10, 4)
        };

        var detector = new SwingPointDetector();

        var result = detector.Detect(candles);

        Assert.Empty(result);
    }

    [Fact]
    public void Detect_WhenCandlesIsNull_ThrowsArgumentNullException()
    {
        var detector = new SwingPointDetector();

        Assert.Throws<ArgumentNullException>(
            () => detector.Detect(null!));
    }

    [Fact]
    public void Detect_WhenCandlesIsEmpty_ReturnsEmptyList()
    {
        var candles = new List<Candle>();

        var detector = new SwingPointDetector();

        var result = detector.Detect(candles);

        Assert.Empty(result);
    }

    [Fact]
    public void Detect_WhenCandlesHaveDifferentAssetIds_ThrowsArgumentException()
    {
        var candles = new List<Candle>
        {
        CreateCandle(10, 12, 9, 11, 0),
        CreateCandle(11, 13, 10, 12, 1),
        CreateCandle(12, 15, 11, 14, 2),
        CreateCandle(13, 14, 10, 12, 3),
        CreateCandle(11, 12, 9, 10, 4)
        };

        candles[2] = new Candle(
            Guid.NewGuid(),
            Timeframe.OneDay,
            12, 15, 11, 14,
            1000,
            StartDate.AddDays(2));

        var detector = new SwingPointDetector();

        Assert.Throws<ArgumentException>(() => detector.Detect(candles));
    }

    [Fact]
    public void Detect_WhenCandlesHaveDifferentTimeframes_ThrowsArgumentException()
    {
        var candles = new List<Candle>
    {
        CreateCandle(10, 12, 9, 11, 0),
        CreateCandle(11, 13, 10, 12, 1),
        CreateCandle(12, 15, 11, 14, 2),
        CreateCandle(13, 14, 10, 12, 3),
        CreateCandle(11, 12, 9, 10, 4)
    };

        candles[2] = new Candle(
            AssetId,
            Timeframe.OneHour,
            12, 15, 11, 14,
            1000,
            StartDate.AddDays(2));

        var detector = new SwingPointDetector();

        Assert.Throws<ArgumentException>(() => detector.Detect(candles));
    }

    [Fact]
    public void Detect_WhenCandlesAreNotInChronologicalOrder_ThrowsArgumentException()
    {
        // Arrange
        var candles = new List<Candle>
        {
        CreateCandle(10, 12, 9, 11, 1),
        CreateCandle(11, 13, 10, 12, 2),
        CreateCandle(12, 14, 11, 13, 5),
        CreateCandle(13, 15, 12, 14, 4),
        CreateCandle(14, 16, 13, 15, 6)
        };

        var detector = new SwingPointDetector();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => detector.Detect(candles));
    }

    [Fact]
    public void Detect_WhenCandlesHaveDuplicateTimestamps_ThrowsArgumentException()
    {
        // Arrange
        var candles = new List<Candle>
        {
        CreateCandle(10, 12, 9, 11, 1),
        CreateCandle(11, 13, 10, 12, 2),
        CreateCandle(12, 14, 11, 13, 2),
        CreateCandle(13, 15, 12, 14, 4),
        CreateCandle(14, 16, 13, 15, 5)
        };

        var detector = new SwingPointDetector();

        // Act & Assert
        Assert.Throws<ArgumentException>(() => detector.Detect(candles));
    }

    [Fact]
    public void Detect_WhenTwoCandlesHaveEqualHighs_DoesNotReturnSwingHigh()
    {
        // Arrange
        var candles = new List<Candle>
        {
        CreateCandle(10, 12, 9, 11, 1),
        CreateCandle(11, 14, 10, 12, 2),
        CreateCandle(12, 14, 11, 13, 3),
        CreateCandle(13, 13, 12, 12, 4),
        CreateCandle(12, 12, 11, 11, 5)
        };

        var detector = new SwingPointDetector();

        // Act
        var result = detector.Detect(candles);

        // Assert
        Assert.DoesNotContain(result, point => point.Type == SwingPointType.High);
    }

    [Fact]
    public void Detect_WhenTwoCandlesHaveEqualLows_DoesNotReturnSwingLow()
    {
        // Arrange
        var candles = new List<Candle>
        {
        CreateCandle(12, 13, 11, 12, 1),
        CreateCandle(12, 13, 9, 11, 2),
        CreateCandle(11, 12, 9, 10, 3),
        CreateCandle(10, 12, 10, 11, 4),
        CreateCandle(11, 13, 11, 12, 5)
        };

        var detector = new SwingPointDetector();

        // Act
        var result = detector.Detect(candles);

        // Assert
        Assert.DoesNotContain(result, point => point.Type == SwingPointType.Low);
    }

    [Fact]
    public void Detect_WhenMultipleSwingPointsExist_ReturnsAllInChronologicalOrder()
    {
        // Arrange
        var candles = new List<Candle>
        {
        CreateCandle(10, 12, 8, 11, 1),
        CreateCandle(11, 14, 7, 13, 2),
        CreateCandle(12, 20, 9, 18, 3),
        CreateCandle(14, 16, 6, 10, 4),
        CreateCandle(10, 15, 5, 8, 5),
        CreateCandle(9, 17, 7, 16, 6),
        CreateCandle(16, 18, 8, 17, 7)
        };

        var detector = new SwingPointDetector();

        // Act
        var result = detector.Detect(candles);

        // Assert
        Assert.Equal(2, result.Count);

        Assert.Equal(SwingPointType.High, result[0].Type);
        Assert.Equal(20m, result[0].Price);
        Assert.Equal(StartDate.AddDays(3), result[0].Timestamp);

        Assert.Equal(SwingPointType.Low, result[1].Type);
        Assert.Equal(5m, result[1].Price);
        Assert.Equal(StartDate.AddDays(5), result[1].Timestamp);
    }

    private static Candle CreateCandle(
        decimal open,
        decimal high,
        decimal low,
        decimal close,
        int day)
    {
        return new Candle(
            AssetId,
            Timeframe.OneDay,
            open,
            high,
            low,
            close,
            1000,
            StartDate.AddDays(day));
    }
}
