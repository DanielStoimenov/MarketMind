using MarketMind.Domain.Common;
using MarketMind.Domain.MarketData.Enums;

namespace MarketMind.Domain.MarketData;

public class Candle : ValueObject
{
    public Candle(Guid assetId, Timeframe timeframe, decimal open, decimal high, decimal low, decimal close, decimal volume, DateTime timestamp)
    {
        if (assetId == Guid.Empty)
            throw new ArgumentException("AssetId is required");

        if (!Enum.IsDefined(timeframe))
            throw new ArgumentException($"Unsupported timeframe: {timeframe}");

        if (open <= 0)
            throw new ArgumentException("Open must be greater than zero");

        if (high <= 0)
            throw new ArgumentException("High must be greater than zero");

        if (low <= 0)
            throw new ArgumentException("Low must be greater than zero");

        if (close <= 0)
            throw new ArgumentException("Close must be greater than zero");

        if (volume < 0)
            throw new ArgumentException("Volume cannot be negative");

        if (high < Math.Max(open, close))
            throw new ArgumentException("Invalid Candle's high value");

        if (low > Math.Min(open, close))
            throw new ArgumentException("Invalid Candle's low value");

        if (timestamp == default)
            throw new ArgumentException("Timestamp is required");

        AssetId = assetId;
        Timeframe = timeframe;
        Open = open;
        High = high;
        Low = low;
        Close = close;
        Volume = volume;
        Timestamp = timestamp;
    }

    public Guid AssetId { get; }
    public DateTime Timestamp { get; }
    public Timeframe Timeframe { get; }
    public decimal Open { get; }
    public decimal High { get; }
    public decimal Low { get; }
    public decimal Close { get; }
    public decimal Volume { get; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return AssetId;
        yield return Timestamp;
        yield return Timeframe;
        yield return Open;
        yield return High;
        yield return Low;
        yield return Close;
        yield return Volume;
    }
}