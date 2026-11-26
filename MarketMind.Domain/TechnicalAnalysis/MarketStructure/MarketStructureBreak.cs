using MarketMind.Domain.MarketData;
using MarketMind.Domain.MarketData.Enums;
using MarketMind.Domain.TechnicalAnalysis.Enums;

namespace MarketMind.Domain.TechnicalAnalysis.MarketStructure;

public class MarketStructureBreak
{
    public Guid Id { get; }
    public Guid AssetId { get; }
    public Timeframe Timeframe { get; }
    public StructureBreakType Type { get; }
    public TrendDirection Direction { get; }
    public SwingPoint BrokenSwingPoint { get; }
    public decimal ClosePrice { get; }
    public DateTime Timestamp { get; }

    public MarketStructureBreak(
        Guid assetId, 
        Timeframe timeframe, 
        StructureBreakType type, 
        TrendDirection direction, 
        SwingPoint brokenSwingPoint, 
        decimal closePrice, 
        DateTime timestamp)
    {
        if (assetId == Guid.Empty)
            throw new ArgumentException("AssetId is required");

        if (!Enum.IsDefined(timeframe))
            throw new ArgumentException($"Unsupported timeframe: {timeframe}");

        if (!Enum.IsDefined(type))
            throw new ArgumentException($"Unsupported type: {type}");

        if (brokenSwingPoint is null)
            throw new ArgumentNullException(nameof(brokenSwingPoint));

        if (direction == TrendDirection.Neutral || !Enum.IsDefined(direction))
            throw new ArgumentException($"Unsupported direction: {direction}");

        if (direction == TrendDirection.Bullish && brokenSwingPoint.Type != SwingPointType.High)
            throw new ArgumentException("Bullish break must break a Swing High");

        if (direction == TrendDirection.Bearish && brokenSwingPoint.Type != SwingPointType.Low)
            throw new ArgumentException("Bearish break must break a Swing Low");

        if (brokenSwingPoint.AssetId != assetId)
            throw new ArgumentException("BrokenSwingPoint must belong to the same asset");

        if (brokenSwingPoint.Timeframe != timeframe)
            throw new ArgumentException("BrokenSwingPoint must belong to the same timeframe");

        if (closePrice <= 0)
            throw new ArgumentException("ClosePrice must be greater than zero");

        if (timestamp == default)
            throw new ArgumentException("Timestamp is required");

        if (timestamp < brokenSwingPoint.Timestamp)
            throw new ArgumentException("Break timestamp cannot be earlier than the broken swing point timestamp");

        Id = Guid.NewGuid();
        AssetId = assetId;
        Timeframe = timeframe;
        Type = type;
        Direction = direction;
        BrokenSwingPoint = brokenSwingPoint;
        ClosePrice = closePrice;
        Timestamp = timestamp;
    }
}