using MarketMind.Agents.MarketIntelligence;
using MarketMind.Domain.MarketData;
using MarketMind.Domain.MarketData.Enums;
using MarketMind.Domain.TechnicalAnalysis.Enums;

namespace Tests.MarketIntelligence;

public class MarketStructureAnalyzerTests
{
    private static readonly Guid AssetId = Guid.NewGuid();
    private static readonly DateTime StartDate = new(2026, 1, 1);

    [Fact]
    public void Analyze_WhenHigherHighsAndHigherLows_ReturnsBullish()
    {
        // Arrange
        var points = new List<SwingPoint>
        {
            CreateSwingPoint(100, SwingPointType.High, 1),
            CreateSwingPoint(90, SwingPointType.Low, 2),
            CreateSwingPoint(110, SwingPointType.High, 3),
            CreateSwingPoint(95, SwingPointType.Low, 4)
        };

        var analyzer = new MarketStructureAnalyzer();

        // Act
        var result = analyzer.Analyze(points);

        // Assert
        Assert.Equal(TrendDirection.Bullish, result.Direction);
    }

    [Fact]
    public void Analyze_WhenLowerHighsAndLowerLows_ReturnsBearish()
    {
        // Arrange
        var points = new List<SwingPoint>
        {
            CreateSwingPoint(120, SwingPointType.High, 1),
            CreateSwingPoint(110, SwingPointType.Low, 2),
            CreateSwingPoint(115, SwingPointType.High, 3),
            CreateSwingPoint(100, SwingPointType.Low, 4)
        };

        var analyzer = new MarketStructureAnalyzer();

        // Act
        var result = analyzer.Analyze(points);

        // Assert
        Assert.Equal(TrendDirection.Bearish, result.Direction);
    }

    [Fact]
    public void Analyze_WhenStructureIsMixed_ReturnsNeutral()
    {
        // Arrange
        var points = new List<SwingPoint>
        {
            CreateSwingPoint(100, SwingPointType.High, 1),
            CreateSwingPoint(90, SwingPointType.Low, 2),
            CreateSwingPoint(110, SwingPointType.High, 3),
            CreateSwingPoint(85, SwingPointType.Low, 4)
        };

        var analyzer = new MarketStructureAnalyzer();

        // Act
        var result = analyzer.Analyze(points);

        // Assert
        Assert.Equal(TrendDirection.Neutral, result.Direction);
    }

    [Fact]
    public void Analyze_WhenHighsAndLowsAreEqual_ReturnsNeutral()
    {
        // Arrange
        var points = new List<SwingPoint>
        {
            CreateSwingPoint(100, SwingPointType.High, 1),
            CreateSwingPoint(90, SwingPointType.Low, 2),
            CreateSwingPoint(100, SwingPointType.High, 3),
            CreateSwingPoint(90, SwingPointType.Low, 4)
        };

        var analyzer = new MarketStructureAnalyzer();

        // Act
        var result = analyzer.Analyze(points);

        // Assert
        Assert.Equal(TrendDirection.Neutral, result.Direction);
    }


    [Fact]
    public void Analyze_WhenSwingPointsIsNull_ThrowsArgumentNullException()
    {
        // Arrange
        var analyzer = new MarketStructureAnalyzer();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(
            () => analyzer.Analyze(null!));
    }

    [Fact]
    public void Analyze_WhenSwingPointsIsEmpty_ThrowsArgumentException()
    {
        // Arrange
        var analyzer = new MarketStructureAnalyzer();

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => analyzer.Analyze(new List<SwingPoint>()));
    }

    [Fact]
    public void Analyze_WhenSwingPointsBelongToDifferentAssets_ThrowsArgumentException()
    {
        // Arrange
        var points = new List<SwingPoint>
    {
        CreateSwingPoint(100, SwingPointType.High, 1),
        CreateSwingPoint(90, SwingPointType.Low, 2),
        new SwingPoint(
            Guid.NewGuid(),
            StartDate.AddDays(3),
            Timeframe.OneDay,
            110,
            SwingPointType.High),
        CreateSwingPoint(95, SwingPointType.Low, 4)
    };

        var analyzer = new MarketStructureAnalyzer();

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => analyzer.Analyze(points));
    }

    [Fact]
    public void Analyze_WhenSwingPointsHaveDifferentTimeframes_ThrowsArgumentException()
    {
        // Arrange
        var points = new List<SwingPoint>
    {
        CreateSwingPoint(100, SwingPointType.High, 1),
        CreateSwingPoint(90, SwingPointType.Low, 2),
        new SwingPoint(
            AssetId,
            StartDate.AddDays(3),
            Timeframe.FourHours,
            110,
            SwingPointType.High),
        CreateSwingPoint(95, SwingPointType.Low, 4)
    };

        var analyzer = new MarketStructureAnalyzer();

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => analyzer.Analyze(points));
    }

    [Fact]
    public void Analyze_WhenSwingPointsAreNotChronological_ThrowsArgumentException()
    {
        // Arrange
        var points = new List<SwingPoint>
    {
        CreateSwingPoint(100, SwingPointType.High, 1),
        CreateSwingPoint(90, SwingPointType.Low, 3),
        CreateSwingPoint(110, SwingPointType.High, 2),
        CreateSwingPoint(95, SwingPointType.Low, 4)
    };

        var analyzer = new MarketStructureAnalyzer();

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => analyzer.Analyze(points));
    }

    [Fact]
    public void Analyze_WhenThereAreNotEnoughSwingHighs_ThrowsArgumentException()
    {
        // Arrange
        var points = new List<SwingPoint>
    {
        CreateSwingPoint(100, SwingPointType.High, 1),
        CreateSwingPoint(90, SwingPointType.Low, 2),
        CreateSwingPoint(95, SwingPointType.Low, 3)
    };

        var analyzer = new MarketStructureAnalyzer();

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => analyzer.Analyze(points));
    }

    [Fact]
    public void Analyze_WhenThereAreNotEnoughSwingLows_ThrowsArgumentException()
    {
        // Arrange
        var points = new List<SwingPoint>
    {
        CreateSwingPoint(100, SwingPointType.High, 1),
        CreateSwingPoint(110, SwingPointType.High, 2),
        CreateSwingPoint(90, SwingPointType.Low, 3)
    };

        var analyzer = new MarketStructureAnalyzer();

        // Act & Assert
        Assert.Throws<ArgumentException>(
            () => analyzer.Analyze(points));
    }


    private static SwingPoint CreateSwingPoint(
        decimal price,
        SwingPointType type,
        int day)
    {
        return new SwingPoint(
            AssetId,
            StartDate.AddDays(day),
            Timeframe.OneDay,
            price,
            type);
    }
}
