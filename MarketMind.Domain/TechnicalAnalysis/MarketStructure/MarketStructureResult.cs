
using MarketMind.Domain.MarketData;
using MarketMind.Domain.TechnicalAnalysis.Enums;

namespace MarketMind.Domain.TechnicalAnalysis.MarketStructure;

public class MarketStructureResult
{
    public Guid AssetId { get; }
    public TrendDirection Direction { get; }
    public SwingPoint PreviousHigh { get; }
    public SwingPoint LatestHigh { get; }
    public SwingPoint PreviousLow { get; }
    public SwingPoint LatestLow { get; }
    public DateTime Timestamp { get; }

    public MarketStructureResult(
        Guid assetId,
        TrendDirection direction,
        SwingPoint previousHigh,
        SwingPoint latestHigh,
        SwingPoint previousLow,
        SwingPoint latestLow,
        DateTime timestamp)
    {
        if (assetId == Guid.Empty)
        {
            throw new ArgumentException("AssetId is required");
        }

        if (!Enum.IsDefined(direction))
        {
            throw new ArgumentException("Invalid trend direction");
        }


        ArgumentNullException.ThrowIfNull(previousHigh);
        ArgumentNullException.ThrowIfNull(latestHigh);
        ArgumentNullException.ThrowIfNull(previousLow);
        ArgumentNullException.ThrowIfNull(latestLow);

        if (timestamp == default) 
        {
            throw new ArgumentException("Timestamp is required");
        }
            
        AssetId = assetId;
        Direction = direction;
        PreviousHigh = previousHigh;
        LatestHigh = latestHigh;
        PreviousLow = previousLow;
        LatestLow = latestLow;
        Timestamp = timestamp;
    }
}
