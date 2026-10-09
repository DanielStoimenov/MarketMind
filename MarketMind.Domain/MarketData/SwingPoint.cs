using MarketMind.Domain.Common;
using MarketMind.Domain.MarketData.Enums;

namespace MarketMind.Domain.MarketData;

public class SwingPoint : ValueObject
{
    public SwingPoint(Guid assetId, DateTime timestamp, Timeframe timeframe, decimal price, SwingPointType type)
    {
        if (assetId == Guid.Empty)
            throw new ArgumentException("AssetId is required");

        if (price <= 0)
            throw new ArgumentException("Price must be greater than zero");

        if (!Enum.IsDefined(timeframe))
            throw new ArgumentException($"Unsupported timeframe: {timeframe}");

        if (!Enum.IsDefined(type))
            throw new ArgumentException($"Unsupported type: {type}");

        if (timestamp == default)
            throw new ArgumentException("Timestamp is required");

        AssetId = assetId;
        Timestamp = timestamp;
        Timeframe = timeframe;
        Price = price;
        Type = type;
    }

    public Guid AssetId { get; }
    public DateTime Timestamp { get; }
    public Timeframe Timeframe { get; }
    public decimal Price { get; }
    public SwingPointType Type { get; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return AssetId;
        yield return Timestamp;
        yield return Timeframe;
        yield return Price;
        yield return Type;
    }
}