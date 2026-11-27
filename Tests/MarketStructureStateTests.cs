using MarketMind.Domain.MarketData.Enums;
using MarketMind.Domain.TechnicalAnalysis.Enums;
using MarketMind.Domain.TechnicalAnalysis.MarketStructure;

namespace Tests;

public class MarketStructureStateTests
{
    [Fact]
    public void Constructor_WhenValidArgumentsProvided_ShouldCreateInitialState()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var timeframe = Timeframe.OneDay;

        // Act
        var state = new MarketStructureState(assetId, timeframe);

        // Assert
        Assert.NotEqual(Guid.Empty, state.Id);
        Assert.Equal(assetId, state.AssetId);
        Assert.Equal(timeframe, state.Timeframe);
        Assert.Equal(TrendDirection.Neutral, state.Direction);
        Assert.Null(state.ActiveSwingHigh);
        Assert.Null(state.ActiveSwingLow);
        Assert.False(state.IsReadyForAnalysis);
        Assert.Empty(state.Breaks);
    }

    [Fact]
    public void Constructor_WhenAssetIdIsEmpty_ShouldThrowArgumentException()
    {
        // Arrange
        var timeframe = Timeframe.OneDay;

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => new MarketStructureState(Guid.Empty, timeframe));
    }

    [Fact]
    public void Constructor_WhenTimeframeIsInvalid_ShouldThrowArgumentException()
    {
        // Arrange
        var assetId = Guid.NewGuid();
        var invalidTimeframe = (Timeframe)999;

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => new MarketStructureState(assetId, invalidTimeframe));
    }

    [Fact]
    public void InitializeDirection_WhenCurrentDirectionIsNeutral_ShouldSetDirection()
    {
        // Arrange
        var state = new MarketStructureState(
            Guid.NewGuid(),
            Timeframe.OneDay);

        // Act
        state.InitializeDirection(TrendDirection.Bullish);

        // Assert
        Assert.Equal(TrendDirection.Bullish, state.Direction);
    }

    [Fact]
    public void ChangeDirection_WhenCurrentDirectionIsBullishAndNewDirectionIsBearish_ShouldChangeDirection()
    {
        // Arrange
        var state = new MarketStructureState(Guid.NewGuid(), Timeframe.OneDay);
        state.InitializeDirection(TrendDirection.Bullish);

        // Act
        state.ChangeDirection(TrendDirection.Bearish);

        // Assert
        Assert.Equal(TrendDirection.Bearish, state.Direction);
    }

    [Fact]
    public void ChangeDirection_WhenCurrentDirectionIsBearishAndNewDirectionIsBullish_ShouldChangeDirection()
    {
        // Arrange
        var state = new MarketStructureState(Guid.NewGuid(), Timeframe.OneDay);
        state.InitializeDirection(TrendDirection.Bearish);

        // Act
        state.ChangeDirection(TrendDirection.Bullish);

        // Assert
        Assert.Equal(TrendDirection.Bullish, state.Direction);
    }

    [Fact]
    public void ChangeDirection_WhenCurrentDirectionIsBullishAndNewDirectionIsNeutral_ShouldClearActiveLevels()
    {
        // Arrange
        var state = new MarketStructureState(Guid.NewGuid(), Timeframe.OneDay);
        state.InitializeDirection(TrendDirection.Bullish);

        // Act
        state.ChangeDirection(TrendDirection.Neutral);

        // Assert
        Assert.Equal(TrendDirection.Neutral, state.Direction);
        Assert.Null(state.ActiveSwingHigh);
        Assert.Null(state.ActiveSwingLow);
        Assert.False(state.IsReadyForAnalysis);
    }

    [Fact]
    public void ChangeDirection_WhenCurrentDirectionIsBearishAndNewDirectionIsNeutral_ShouldClearActiveLevels()
    {
        // Arrange
        var state = new MarketStructureState(Guid.NewGuid(), Timeframe.OneDay);
        state.InitializeDirection(TrendDirection.Bearish);

        // Act
        state.ChangeDirection(TrendDirection.Neutral);

        // Assert
        Assert.Equal(TrendDirection.Neutral, state.Direction);
        Assert.Null(state.ActiveSwingHigh);
        Assert.Null(state.ActiveSwingLow);
        Assert.False(state.IsReadyForAnalysis);
    }

    [Fact]
    public void ChangeDirection_WhenNewDirectionIsSameAsCurrent_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var state = new MarketStructureState(Guid.NewGuid(), Timeframe.OneDay);
        state.InitializeDirection(TrendDirection.Bullish);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => state.ChangeDirection(TrendDirection.Bullish));
    }

    [Fact]
    public void ChangeDirection_WhenCurrentDirectionIsNeutral_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var state = new MarketStructureState(Guid.NewGuid(), Timeframe.OneDay);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => state.ChangeDirection(TrendDirection.Bullish));
    }

    [Fact]
    public void ChangeDirection_WhenNewDirectionIsInvalid_ShouldThrowArgumentException()
    {
        // Arrange
        var state = new MarketStructureState(Guid.NewGuid(), Timeframe.OneDay);
        state.InitializeDirection(TrendDirection.Bullish);

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => state.ChangeDirection((TrendDirection)999));
    }

    [Fact]
    public void ChangeDirection_WhenNewDirectionIsInvalid_ShouldKeepCurrentDirectionUnchanged()
    {
        // Arrange
        var state = new MarketStructureState(Guid.NewGuid(), Timeframe.OneDay);
        state.InitializeDirection(TrendDirection.Bullish);

        // Act
        Assert.Throws<ArgumentException>(
            () => state.ChangeDirection((TrendDirection)999));

        // Assert
        Assert.Equal(TrendDirection.Bullish, state.Direction);
    }
}