using MarketMind.Domain.MarketData;
using MarketMind.Domain.MarketData.Enums;
using MarketMind.Domain.TechnicalAnalysis.Enums;
using MarketMind.Domain.TechnicalAnalysis.MarketStructure;

namespace MarketMind.Agents.MarketIntelligence;

public class MarketStructureAnalyzer
{
    public MarketStructureResult Analyze(IReadOnlyList<SwingPoint> swingPoints)
    {
        ArgumentNullException.ThrowIfNull(swingPoints);

        if (swingPoints.Count == 0)
        {
            throw new ArgumentException("Swing points collection cannot be empty.", nameof(swingPoints));
        }

        var assetId = swingPoints[0].AssetId;
        var timeframe = swingPoints[0].Timeframe;

        if (swingPoints.Any(point => point.AssetId != assetId))
        {
            throw new ArgumentException("All swing points must belong to the same asset.", nameof(swingPoints));
        }

        if (swingPoints.Any(point => point.Timeframe != timeframe))
        {
            throw new ArgumentException("All swing points must have the same timeframe.", nameof(swingPoints));
        }

        for (int i = 1; i < swingPoints.Count; i++)
        {
            if (swingPoints[i].Timestamp <= swingPoints[i - 1].Timestamp)
            {
                throw new ArgumentException("Swing points must be ordered chronologically.", nameof(swingPoints));
            }
        }

        var swingHighs = swingPoints
            .Where(point => point.Type == SwingPointType.High)
            .ToList();

        var swingLows = swingPoints
            .Where(point => point.Type == SwingPointType.Low)
            .ToList();

        if (swingHighs.Count < 2)
        {
            throw new ArgumentException("At least two Swing High points are required.", nameof(swingPoints));
        }

        if (swingLows.Count < 2)
        {
            throw new ArgumentException("At least two Swing Low points are required.", nameof(swingPoints));
        }

        var previousHigh = swingHighs[^2];
        var latestHigh = swingHighs[^1];

        var previousLow = swingLows[^2];
        var latestLow = swingLows[^1];

        bool isHigherHigh = latestHigh.Price > previousHigh.Price;
        bool isLowerHigh = latestHigh.Price < previousHigh.Price;

        bool isHigherLow = latestLow.Price > previousLow.Price;
        bool isLowerLow = latestLow.Price < previousLow.Price;

        TrendDirection direction;

        if (isHigherHigh && isHigherLow)
        {
            direction = TrendDirection.Bullish;
        }
        else if (isLowerHigh && isLowerLow)
        {
            direction = TrendDirection.Bearish;
        }
        else
        {
            direction = TrendDirection.Neutral;
        }

        return new MarketStructureResult(
            assetId,
            direction,
            previousHigh,
            latestHigh,
            previousLow,
            latestLow,
            swingPoints[^1].Timestamp);
    }
}