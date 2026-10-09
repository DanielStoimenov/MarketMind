using MarketMind.Domain.Common;

namespace MarketMind.Domain.TechnicalAnalysis.Indicators;

public class RsiResult : ValueObject
{
    public RsiResult(Guid assetId, int period, decimal value, DateTime timestamp)
    {
        if (assetId == Guid.Empty)
            throw new ArgumentException("AssetId is required");

        if (period <= 0)
            throw new ArgumentException("Period must be greater than zero");

        if (value < 0 || value > 100)
            throw new ArgumentException("Value must be in range from 0 to 100");

        if (timestamp == default)
            throw new ArgumentException("Timestamp is required");

        AssetId = assetId;
        Period = period;
        Value = value;
        Timestamp = timestamp;
    }

    public Guid AssetId { get; }
    public int Period { get; }
    public decimal Value { get; }
    public DateTime Timestamp { get; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return AssetId;
        yield return Period;
        yield return Value;
        yield return Timestamp;
    }
}