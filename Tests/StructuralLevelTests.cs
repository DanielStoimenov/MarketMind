using MarketMind.Domain.MarketData;
using MarketMind.Domain.MarketData.Enums;
using MarketMind.Domain.TechnicalAnalysis.MarketStructure;

namespace Tests;

public class StructuralLevelTests
{
    [Fact]
    public void Constructor_WhenValidSwingPointProvided_ShouldCreateStructuralLevel()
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

        // Act
        var structuralLevel = new StructuralLevel(swingPoint);

        // Assert
        Assert.Same(swingPoint, structuralLevel.SwingPoint);
        Assert.False(structuralLevel.IsBroken);
    }

    [Fact]
    public void Constructor_WhenSwingPointIsNull_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => new StructuralLevel(null!));
    }

    [Fact]
    public void MarkAsBroken_WhenCalled_ShouldSetIsBrokenToTrue()
    {
        // Arrange
        var swingPoint = new SwingPoint(
            Guid.NewGuid(),
            new DateTime(2026, 1, 10),
            Timeframe.OneDay,
            150m,
            SwingPointType.High);

        var structuralLevel = new StructuralLevel(swingPoint);

        // Act
        structuralLevel.MarkAsBroken();

        // Assert
        Assert.True(structuralLevel.IsBroken);
    }
}