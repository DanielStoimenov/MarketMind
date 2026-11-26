using MarketMind.Domain.MarketData;
using MarketMind.Domain.MarketData.Enums;
using MarketMind.Domain.TechnicalAnalysis.Enums;
using MarketMind.Domain.TechnicalAnalysis.MarketStructure;

namespace Tests;

public class MarketStructureBreakTests
{
    [Fact]
    public void Constructor_WhenValidBullishBosProvided_ShouldCreateMarketStructureBreak()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;
        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.High);

        var closePrice = 155m;
        var timestamp = new DateTime(2026, 1, 11);

        // Act
        var marketStructureBreak = new MarketStructureBreak(
            assetId,
            timeframe,
            StructureBreakType.BOS,
            TrendDirection.Bullish,
            swingPoint,
            closePrice,
            timestamp);

        // Assert
        Assert.NotEqual(Guid.Empty, marketStructureBreak.Id);
        Assert.Equal(assetId, marketStructureBreak.AssetId);
        Assert.Equal(timeframe, marketStructureBreak.Timeframe);
        Assert.Equal(StructureBreakType.BOS, marketStructureBreak.Type);
        Assert.Equal(TrendDirection.Bullish, marketStructureBreak.Direction);
        Assert.Same(swingPoint, marketStructureBreak.BrokenSwingPoint);
        Assert.Equal(closePrice, marketStructureBreak.ClosePrice);
        Assert.Equal(timestamp, marketStructureBreak.Timestamp);
    }

    [Fact]
    public void Constructor_WhenAssetIdIsEmpty_ShouldThrowArgumentException()
    {
        // Arrange
        var timeframe = Timeframe.OneDay;
        var assetId = Guid.NewGuid();

        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.High);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureBreak(
                Guid.Empty,
                timeframe,
                StructureBreakType.BOS,
                TrendDirection.Bullish,
                swingPoint,
                155m,
                new DateTime(2026, 1, 11)));
    }

    [Fact]
    public void Constructor_WhenTimeframeIsInvalid_ShouldThrowArgumentException()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.High);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureBreak(
                assetId,
                (Timeframe)999,
                StructureBreakType.BOS,
                TrendDirection.Bullish,
                swingPoint,
                155m,
                new DateTime(2026, 1, 11)));
    }

    [Fact]
    public void Constructor_WhenTypeIsInvalid_ShouldThrowArgumentException()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.High);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureBreak(
                assetId,
                timeframe,
                (StructureBreakType)999,
                TrendDirection.Bullish,
                swingPoint,
                155m,
                new DateTime(2026, 1, 11)));
    }

    [Fact]
    public void Constructor_WhenDirectionIsNeutral_ShouldThrowArgumentException()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.High);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureBreak(
                assetId,
                timeframe,
                StructureBreakType.BOS,
                TrendDirection.Neutral,
                swingPoint,
                155m,
                new DateTime(2026, 1, 11)));
    }

    [Fact]
    public void Constructor_WhenDirectionIsInvalid_ShouldThrowArgumentException()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.High);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureBreak(
                assetId,
                timeframe,
                StructureBreakType.BOS,
                (TrendDirection)999,
                swingPoint,
                155m,
                new DateTime(2026, 1, 11)));
    }

    [Fact]
    public void Constructor_WhenBrokenSwingPointIsNull_ShouldThrowArgumentNullException()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            new MarketStructureBreak(
                assetId,
                timeframe,
                StructureBreakType.BOS,
                TrendDirection.Bullish,
                null!,
                155m,
                new DateTime(2026, 1, 11)));
    }

    [Fact]
    public void Constructor_WhenBrokenSwingPointBelongsToDifferentAsset_ShouldThrowArgumentException()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var differentAssetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        var swingPoint = new SwingPoint(
            differentAssetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.High);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureBreak(
                assetId,
                timeframe,
                StructureBreakType.BOS,
                TrendDirection.Bullish,
                swingPoint,
                155m,
                new DateTime(2026, 1, 11)));
    }

    [Fact]
    public void Constructor_WhenBrokenSwingPointBelongsToDifferentTimeframe_ShouldThrowArgumentException()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            Timeframe.FourHours,
            150m,
            SwingPointType.High);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureBreak(
                assetId,
                timeframe,
                StructureBreakType.BOS,
                TrendDirection.Bullish,
                swingPoint,
                155m,
                new DateTime(2026, 1, 11)));
    }

    [Fact]
    public void Constructor_WhenClosePriceIsZero_ShouldThrowArgumentException()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.High);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureBreak(
                assetId,
                timeframe,
                StructureBreakType.BOS,
                TrendDirection.Bullish,
                swingPoint,
                0m,
                new DateTime(2026, 1, 11)));
    }

    [Fact]
    public void Constructor_WhenClosePriceIsNegative_ShouldThrowArgumentException()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.High);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureBreak(
                assetId,
                timeframe,
                StructureBreakType.BOS,
                TrendDirection.Bullish,
                swingPoint,
                -10m,
                new DateTime(2026, 1, 11)));
    }

    [Fact]
    public void Constructor_WhenTimestampIsDefault_ShouldThrowArgumentException()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.High);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureBreak(
                assetId,
                timeframe,
                StructureBreakType.BOS,
                TrendDirection.Bullish,
                swingPoint,
                155m,
                default));
    }

    [Fact]
    public void Constructor_WhenTimestampIsEarlierThanBrokenSwingPoint_ShouldThrowArgumentException()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.High);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureBreak(
                assetId,
                timeframe,
                StructureBreakType.BOS,
                TrendDirection.Bullish,
                swingPoint,
                155m,
                new DateTime(2026, 1, 9)));
    }

    [Fact]
    public void Constructor_WhenBullishBreakTargetsSwingLow_ShouldThrowArgumentException()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.Low);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureBreak(
                assetId,
                timeframe,
                StructureBreakType.BOS,
                TrendDirection.Bullish,
                swingPoint,
                155m,
                new DateTime(2026, 1, 11)));
    }

    [Fact]
    public void Constructor_WhenBearishBreakTargetsSwingHigh_ShouldThrowArgumentException()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.High);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new MarketStructureBreak(
                assetId,
                timeframe,
                StructureBreakType.BOS,
                TrendDirection.Bearish,
                swingPoint,
                145m,
                new DateTime(2026, 1, 11)));
    }

    [Fact]
    public void Constructor_WhenValidBearishBosProvided_ShouldCreateMarketStructureBreak()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.Low);

        var closePrice = 145m;
        var timestamp = new DateTime(2026, 1, 11);

        // Act
        var marketStructureBreak = new MarketStructureBreak(
            assetId,
            timeframe,
            StructureBreakType.BOS,
            TrendDirection.Bearish,
            swingPoint,
            closePrice,
            timestamp);

        // Assert
        Assert.NotEqual(Guid.Empty, marketStructureBreak.Id);
        Assert.Equal(assetId, marketStructureBreak.AssetId);
        Assert.Equal(timeframe, marketStructureBreak.Timeframe);
        Assert.Equal(StructureBreakType.BOS, marketStructureBreak.Type);
        Assert.Equal(TrendDirection.Bearish, marketStructureBreak.Direction);
        Assert.Same(swingPoint, marketStructureBreak.BrokenSwingPoint);
        Assert.Equal(closePrice, marketStructureBreak.ClosePrice);
        Assert.Equal(timestamp, marketStructureBreak.Timestamp);
    }

    [Fact]
    public void Constructor_WhenValidBullishChochProvided_ShouldCreateMarketStructureBreak()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.High);

        var closePrice = 155m;
        var timestamp = new DateTime(2026, 1, 11);

        // Act
        var marketStructureBreak = new MarketStructureBreak(
            assetId,
            timeframe,
            StructureBreakType.CHoCH,
            TrendDirection.Bullish,
            swingPoint,
            closePrice,
            timestamp);

        // Assert
        Assert.NotEqual(Guid.Empty, marketStructureBreak.Id);
        Assert.Equal(assetId, marketStructureBreak.AssetId);
        Assert.Equal(timeframe, marketStructureBreak.Timeframe);
        Assert.Equal(StructureBreakType.CHoCH, marketStructureBreak.Type);
        Assert.Equal(TrendDirection.Bullish, marketStructureBreak.Direction);
        Assert.Same(swingPoint, marketStructureBreak.BrokenSwingPoint);
        Assert.Equal(closePrice, marketStructureBreak.ClosePrice);
        Assert.Equal(timestamp, marketStructureBreak.Timestamp);
    }

    [Fact]
    public void Constructor_WhenValidBearishChochProvided_ShouldCreateMarketStructureBreak()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        var swingPoint = new SwingPoint(
            assetId,
            new DateTime(2026, 1, 10),
            timeframe,
            150m,
            SwingPointType.Low);

        var closePrice = 145m;
        var timestamp = new DateTime(2026, 1, 11);

        // Act
        var marketStructureBreak = new MarketStructureBreak(
            assetId,
            timeframe,
            StructureBreakType.CHoCH,
            TrendDirection.Bearish,
            swingPoint,
            closePrice,
            timestamp);

        // Assert
        Assert.NotEqual(Guid.Empty, marketStructureBreak.Id);
        Assert.Equal(assetId, marketStructureBreak.AssetId);
        Assert.Equal(timeframe, marketStructureBreak.Timeframe);
        Assert.Equal(StructureBreakType.CHoCH, marketStructureBreak.Type);
        Assert.Equal(TrendDirection.Bearish, marketStructureBreak.Direction);
        Assert.Same(swingPoint, marketStructureBreak.BrokenSwingPoint);
        Assert.Equal(closePrice, marketStructureBreak.ClosePrice);
        Assert.Equal(timestamp, marketStructureBreak.Timestamp);
    }
}