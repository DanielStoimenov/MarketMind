using MarketMind.Domain.MarketData;
using MarketMind.Domain.MarketData.Enums;
using MarketMind.Domain.TechnicalAnalysis.Enums;
using MarketMind.Domain.TechnicalAnalysis.MarketStructure;

namespace Tests;

public class MarketStructureResultTests
{
    private static readonly Guid AssetId = Guid.NewGuid();
    private static readonly DateTime StartDate = new(2026, 1, 1);

    [Fact]
    public void Constructor_WhenAllPropertiesAreValid_CreatesResult()
    {
        // Arrange
        var previousHigh = CreateSwingPoint(100, SwingPointType.High, 1);
        var latestHigh = CreateSwingPoint(110, SwingPointType.High, 3);
        var previousLow = CreateSwingPoint(90, SwingPointType.Low, 2);
        var latestLow = CreateSwingPoint(95, SwingPointType.Low, 4);

        // Act
        var result = new MarketStructureResult(
            AssetId,
            TrendDirection.Bullish,
            previousHigh,
            latestHigh,
            previousLow,
            latestLow,
            StartDate.AddDays(4));

        // Assert
        Assert.Equal(AssetId, result.AssetId);
        Assert.Equal(TrendDirection.Bullish, result.Direction);
        Assert.Equal(previousHigh, result.PreviousHigh);
        Assert.Equal(latestHigh, result.LatestHigh);
        Assert.Equal(previousLow, result.PreviousLow);
        Assert.Equal(latestLow, result.LatestLow);
        Assert.Equal(StartDate.AddDays(4), result.Timestamp);
    }

    [Fact]
    public void Constructor_WhenAssetIdIsEmpty_ThrowsArgumentException()
    {
        // Arrange
        var points = CreateValidSwingPoints();

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureResult(
                Guid.Empty,
                TrendDirection.Bullish,
                points[0],
                points[1],
                points[2],
                points[3],
                StartDate.AddDays(4)));
    }

    [Fact]
    public void Constructor_WhenDirectionIsInvalid_ThrowsArgumentException()
    {
        // Arrange
        var points = CreateValidSwingPoints();

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureResult(
                AssetId,
                (TrendDirection)999,
                points[0],
                points[1],
                points[2],
                points[3],
                StartDate.AddDays(4)));
    }

    [Fact]
    public void Constructor_WhenPreviousHighIsNull_ThrowsArgumentNullException()
    {
        var points = CreateValidSwingPoints();

        Assert.Throws<ArgumentNullException>(() =>
            new MarketStructureResult(
                AssetId,
                TrendDirection.Bullish,
                null!,
                points[1],
                points[2],
                points[3],
                StartDate.AddDays(4)));
    }

    [Fact]
    public void Constructor_WhenLatestHighIsNull_ThrowsArgumentNullException()
    {
        var points = CreateValidSwingPoints();

        Assert.Throws<ArgumentNullException>(() =>
            new MarketStructureResult(
                AssetId,
                TrendDirection.Bullish,
                points[0],
                null!,
                points[2],
                points[3],
                StartDate.AddDays(4)));
    }

    [Fact]
    public void Constructor_WhenPreviousLowIsNull_ThrowsArgumentNullException()
    {
        var points = CreateValidSwingPoints();

        Assert.Throws<ArgumentNullException>(() =>
            new MarketStructureResult(
                AssetId,
                TrendDirection.Bullish,
                points[0],
                points[1],
                null!,
                points[3],
                StartDate.AddDays(4)));
    }

    [Fact]
    public void Constructor_WhenLatestLowIsNull_ThrowsArgumentNullException()
    {
        var points = CreateValidSwingPoints();

        Assert.Throws<ArgumentNullException>(() =>
            new MarketStructureResult(
                AssetId,
                TrendDirection.Bullish,
                points[0],
                points[1],
                points[2],
                null!,
                StartDate.AddDays(4)));
    }

    [Fact]
    public void Constructor_WhenTimestampIsDefault_ThrowsArgumentException()
    {
        var points = CreateValidSwingPoints();

        Assert.Throws<ArgumentException>(() =>
            new MarketStructureResult(
                AssetId,
                TrendDirection.Bullish,
                points[0],
                points[1],
                points[2],
                points[3],
                default));
    }

    [Fact]
    public void Constructor_WhenSwingPointBelongsToDifferentAsset_ThrowsArgumentException()
    {
        // Arrange
        var differentAssetId = Guid.NewGuid();

        var previousHigh = CreateSwingPoint(100, SwingPointType.High, 1);
        var latestHigh = CreateSwingPoint(110, SwingPointType.High, 3, differentAssetId);
        var previousLow = CreateSwingPoint(90, SwingPointType.Low, 2);
        var latestLow = CreateSwingPoint(95, SwingPointType.Low, 4);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureResult(
                AssetId,
                TrendDirection.Bullish,
                previousHigh,
                latestHigh,
                previousLow,
                latestLow,
                StartDate.AddDays(4)));
    }


    [Fact]
    public void Constructor_WhenPreviousHighIsNotHigh_ThrowsArgumentException()
    {
        var previousHigh = CreateSwingPoint(100, SwingPointType.Low, 1);
        var latestHigh = CreateSwingPoint(110, SwingPointType.High, 3);
        var previousLow = CreateSwingPoint(90, SwingPointType.Low, 2);
        var latestLow = CreateSwingPoint(95, SwingPointType.Low, 4);

        Assert.Throws<ArgumentException>(() =>
            new MarketStructureResult(
                AssetId,
                TrendDirection.Bullish,
                previousHigh,
                latestHigh,
                previousLow,
                latestLow,
                StartDate.AddDays(4)));
    }

    [Fact]
    public void Constructor_WhenLatestHighIsNotHigh_ThrowsArgumentException()
    {
        var previousHigh = CreateSwingPoint(100, SwingPointType.High, 1);
        var latestHigh = CreateSwingPoint(110, SwingPointType.Low, 3);
        var previousLow = CreateSwingPoint(90, SwingPointType.Low, 2);
        var latestLow = CreateSwingPoint(95, SwingPointType.Low, 4);

        Assert.Throws<ArgumentException>(() =>
            new MarketStructureResult(
                AssetId,
                TrendDirection.Bullish,
                previousHigh,
                latestHigh,
                previousLow,
                latestLow,
                StartDate.AddDays(4)));
    }

    [Fact]
    public void Constructor_WhenPreviousLowIsNotLow_ThrowsArgumentException()
    {
        var previousHigh = CreateSwingPoint(100, SwingPointType.High, 1);
        var latestHigh = CreateSwingPoint(110, SwingPointType.High, 3);
        var previousLow = CreateSwingPoint(90, SwingPointType.High, 2);
        var latestLow = CreateSwingPoint(95, SwingPointType.Low, 4);

        Assert.Throws<ArgumentException>(() =>
            new MarketStructureResult(
                AssetId,
                TrendDirection.Bullish,
                previousHigh,
                latestHigh,
                previousLow,
                latestLow,
                StartDate.AddDays(4)));
    }

    [Fact]
    public void Constructor_WhenLatestLowIsNotLow_ThrowsArgumentException()
    {
        var previousHigh = CreateSwingPoint(100, SwingPointType.High, 1);
        var latestHigh = CreateSwingPoint(110, SwingPointType.High, 3);
        var previousLow = CreateSwingPoint(90, SwingPointType.Low, 2);
        var latestLow = CreateSwingPoint(95, SwingPointType.High, 4);

        Assert.Throws<ArgumentException>(() =>
            new MarketStructureResult(
                AssetId,
                TrendDirection.Bullish,
                previousHigh,
                latestHigh,
                previousLow,
                latestLow,
                StartDate.AddDays(4)));
    }


    [Fact]
    public void Constructor_WhenPreviousHighIsAfterLatestHigh_ThrowsArgumentException()
    {
        var previousHigh = CreateSwingPoint(100, SwingPointType.High, 3);
        var latestHigh = CreateSwingPoint(110, SwingPointType.High, 1);
        var previousLow = CreateSwingPoint(90, SwingPointType.Low, 2);
        var latestLow = CreateSwingPoint(95, SwingPointType.Low, 4);

        Assert.Throws<ArgumentException>(() =>
            new MarketStructureResult(
                AssetId,
                TrendDirection.Bullish,
                previousHigh,
                latestHigh,
                previousLow,
                latestLow,
                StartDate.AddDays(4)));
    }

    [Fact]
    public void Constructor_WhenPreviousLowIsAfterLatestLow_ThrowsArgumentException()
    {
        var previousHigh = CreateSwingPoint(100, SwingPointType.High, 1);
        var latestHigh = CreateSwingPoint(110, SwingPointType.High, 3);
        var previousLow = CreateSwingPoint(90, SwingPointType.Low, 4);
        var latestLow = CreateSwingPoint(95, SwingPointType.Low, 2);

        Assert.Throws<ArgumentException>(() =>
            new MarketStructureResult(
                AssetId,
                TrendDirection.Bullish,
                previousHigh,
                latestHigh,
                previousLow,
                latestLow,
                StartDate.AddDays(4)));
    }


    private static List<SwingPoint> CreateValidSwingPoints()
    {
        return new List<SwingPoint>
        {
            CreateSwingPoint(100, SwingPointType.High, 1),
            CreateSwingPoint(110, SwingPointType.High, 3),
            CreateSwingPoint(90, SwingPointType.Low, 2),
            CreateSwingPoint(95, SwingPointType.Low, 4)
        };
    }

    private static SwingPoint CreateSwingPoint(
        decimal price,
        SwingPointType type,
        int day,
        Guid? assetId = null)
    {
        return new SwingPoint(
            assetId ?? AssetId,
            StartDate.AddDays(day),
            Timeframe.OneDay,
            price,
            type);
    }
}
