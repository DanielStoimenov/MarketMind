using MarketMind.Domain.MarketData;
using MarketMind.Domain.MarketData.Enums;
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

        if (previousHigh.AssetId != assetId ||
            latestHigh.AssetId != assetId ||
            previousLow.AssetId != assetId ||
            latestLow.AssetId != assetId)
        {
            throw new ArgumentException("All swing points must belong to the same asset.");
        }

        if (previousHigh.Type != SwingPointType.High ||
            latestHigh.Type != SwingPointType.High)
        {
            throw new ArgumentException("PreviousHigh and LatestHigh must be of type High.");
        }

        if (previousLow.Type != SwingPointType.Low ||
            latestLow.Type != SwingPointType.Low)
        {
            throw new ArgumentException("PreviousLow and LatestLow must be of type Low.");
        }

        if (previousHigh.Timestamp >= latestHigh.Timestamp)
        {
            throw new ArgumentException("PreviousHigh must have an earlier timestamp than LatestHigh.");
        }

        if (previousLow.Timestamp >= latestLow.Timestamp)
        {
            throw new ArgumentException("PreviousLow must have an earlier timestamp than LatestLow.");
        }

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
