using MarketMind.Domain.MarketData;
using MarketMind.Domain.MarketData.Enums;
using MarketMind.Infrastructure.TechnicalAnalysis;

namespace Tests;

public class TechnicalAnalysisCalculatorTests
{
    [Fact]
    public void CalculateEma_WithUnorderedCandles_ThrowsArgumentException()
    {
        // Arrange
        List<Candle> candles = CreateCandles(3);

        candles.Reverse();

        var calculator = new TechnicalAnalysisCalculator();

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => calculator.CalculateEma(candles, 2));
    }

    // EMA
    [Fact]
    public void CalculateEma_With10CandlesAndPeriod20_ReturnsNoResults()
    {
        // Arrange
        var calculator = new TechnicalAnalysisCalculator();
        var candles = CreateCandles(10);

        // Act
        var results = calculator.CalculateEma(candles, 20);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void CalculateEma_With30CandlesAndPeriod20_ReturnsResults()
    {
        // Arrange
        var calculator = new TechnicalAnalysisCalculator();
        var candles = CreateCandles(30);

        // Act
        var results = calculator.CalculateEma(candles, 20);

        // Assert
        Assert.NotEmpty(results);
    }

    [Fact]
    public void CalculateEma_With20CandlesAndPeriod0_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var calculator = new TechnicalAnalysisCalculator();
        var candles = CreateCandles(20);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => calculator.CalculateEma(candles, 0));
    }

    [Fact]
    public void CalculateEma_WithDifferentAssets_ThrowsArgumentException()
    {
        // Arrange
        var calculator = new TechnicalAnalysisCalculator();
        var candles = CreateCandles(5);

        var differentAssetCandle = new Candle(
            assetId: Guid.NewGuid(),
            timeframe: candles[0].Timeframe,
            open: 105,
            high: 107,
            low: 103,
            close: 106,
            volume: 1000,
            timestamp: new DateTime(2026, 1, 6));

        candles.Add(differentAssetCandle);

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => calculator.CalculateEma(candles, 3));
    }

    [Fact]
    public void CalculateEma_WithDifferentTimeframes_ThrowsArgumentException()
    {
        // Arrange
        var calculator = new TechnicalAnalysisCalculator();
        var candles = CreateCandles(5);

        var differentTimeframeCandle = new Candle(
            assetId: candles[0].AssetId,
            timeframe: Timeframe.FourHours,
            open: 105,
            high: 107,
            low: 103,
            close: 106,
            volume: 1000,
            timestamp: new DateTime(2026, 1, 6));

        candles.Add(differentTimeframeCandle);

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => calculator.CalculateEma(candles, 3));
    }

    [Fact]
    public void CalculateEma_WithKnownPrices_ReturnsExpectedValue()
    {
        // Arrange
        var calculator = new TechnicalAnalysisCalculator();
        var candles = CreateCandles(4);

        // Act
        var results = calculator.CalculateEma(candles, 3);

        // Assert
        Assert.NotEmpty(results);
        Assert.Equal(102m, results[^1].Value);
    }

    [Fact]
    public void CalculateEma_WithEmptyCandles_ThrowsArgumentException()
    {
        // Arrange
        var candles = new List<Candle>();
        var calculator = new TechnicalAnalysisCalculator();

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => calculator.CalculateEma(candles, 20));
    }


    [Fact]
    public void CalculateEma_WithDuplicateTimestamps_ThrowsArgumentException()
    {
        // Arrange
        List<Candle> candles = CreateCandles(3);

        candles[1] = new Candle(
            assetId: candles[1].AssetId,
            timeframe: candles[1].Timeframe,
            open: candles[1].Open,
            high: candles[1].High,
            low: candles[1].Low,
            close: candles[1].Close,
            volume: candles[1].Volume,
            timestamp: candles[0].Timestamp);

        var calculator = new TechnicalAnalysisCalculator();

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => calculator.CalculateEma(candles, 2));
    }

    [Fact]
    public void CalculateEma_WithNullCandles_ThrowsArgumentNullException()
    {
        // Arrange
        var calculator = new TechnicalAnalysisCalculator();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => calculator.CalculateEma(null!, 20));
    }

    // RSI
    [Fact]
    public void CalculateRsi_With20CandlesAndPeriod14_ReturnsResults()
    {
        // Arrange
        var calculator = new TechnicalAnalysisCalculator();
        var candles = CreateCandles(20);

        // Act
        var results = calculator.CalculateRsi(candles, 14);

        // Assert
        Assert.NotEmpty(results);

        Assert.All(results, result =>
        {
            Assert.InRange(result.Value, 0m, 100m);
            Assert.Equal(candles[0].AssetId, result.AssetId);
            Assert.Equal(14, result.Period);
        });
    }

    [Fact]
    public void CalculateRsi_WithPeriod0_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var calculator = new TechnicalAnalysisCalculator();
        var candles = CreateCandles(20);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => calculator.CalculateRsi(candles, 0));
    }

    [Fact]
    public void CalculateRsi_With10CandlesAndPeriod14_ReturnsNoResults()
    {
        // Arrange
        var calculator = new TechnicalAnalysisCalculator();
        var candles = CreateCandles(10);

        // Act
        var results = calculator.CalculateRsi(candles, 14);

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public void CalculateRsi_WithKnownPrices_ReturnsExpectedValue()
    {
        // Arrange
        List<Candle> candles = CreateCandles(15);
        var calculator = new TechnicalAnalysisCalculator();

        // Act
        List<MarketMind.Domain.TechnicalAnalysis.Indicators.RsiResult> results =
            calculator.CalculateRsi(candles, 14);

        // Assert
        Assert.NotEmpty(results);
        Assert.Equal(100m, results[^1].Value);
    }

    [Fact]
    public void CalculateRsi_WithEmptyCandles_ThrowsArgumentException()
    {
        // Arrange
        var candles = new List<Candle>();
        var calculator = new TechnicalAnalysisCalculator();

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => calculator.CalculateRsi(candles, 14));
    }

    // ATR

    [Fact]
    public void CalculateAtr_With30CandlesAndPeriod14_ReturnsResults()
    {
        // Arrange
        var calculator = new TechnicalAnalysisCalculator();
        var candles = CreateCandles(30);

        // Act
        var results = calculator.CalculateAtr(candles, 14);

        // Assert
        Assert.NotEmpty(results);

        Assert.All(results, result =>
        {
            Assert.True(result.Value >= 0m);
            Assert.Equal(candles[0].AssetId, result.AssetId);
            Assert.Equal(14, result.Period);
        });
    }


    [Fact]
    public void CalculateAtr_With10CandlesAndPeriod14_ReturnsNoResults()
    {
        // Arrange
        var calculator = new TechnicalAnalysisCalculator();
        var candles = CreateCandles(10);

        // Act
        var results = calculator.CalculateAtr(candles, 14);

        // Assert
        Assert.Empty(results);
    }


    [Fact]
    public void CalculateAtr_WithPeriod0_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var calculator = new TechnicalAnalysisCalculator();
        var candles = CreateCandles(20);

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => calculator.CalculateAtr(candles, 0));
    }

    [Fact]
    public void CalculateAtr_WithKnownPrices_ReturnsExpectedValue()
    {
        // Arrange
        Guid assetId = Guid.NewGuid();
        var candles = new List<Candle>();

        for (int i = 0; i < 15; i++)
        {
            decimal close = 100 + i;

            candles.Add(new Candle(
                assetId: assetId,
                timeframe: Timeframe.OneDay,
                open: close,
                high: close + 2,
                low: close - 2,
                close: close,
                volume: 1000,
                timestamp: new DateTime(2026, 1, 1).AddDays(i)
            ));
        }

        var calculator = new TechnicalAnalysisCalculator();

        // Act
        var results = calculator.CalculateAtr(candles, 14);

        // Assert
        Assert.NotEmpty(results);
        Assert.Equal(4m, results[^1].Value);
    }

    [Fact]
    public void CalculateAtr_WithEmptyCandles_ThrowsArgumentException()
    {
        // Arrange
        var candles = new List<Candle>();
        var calculator = new TechnicalAnalysisCalculator();

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => calculator.CalculateAtr(candles, 14));
    }


    private static List<Candle> CreateCandles(int count)
    {
        var assetId = Guid.NewGuid();
        var candles = new List<Candle>();

        for (int i = 0; i < count; i++)
        {
            decimal close = 100 + i;

            candles.Add(new Candle(
                assetId: assetId,
                timeframe: Timeframe.OneDay,
                open: close - 1,
                high: close + 1,
                low: close - 2,
                close: close,
                volume: 1000,
                timestamp: new DateTime(2026, 1, 1).AddDays(i)
            ));
        }

        return candles;
    }
}