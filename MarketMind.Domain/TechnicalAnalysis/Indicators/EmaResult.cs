using MarketMind.Domain.Common;

namespace MarketMind.Domain.TechnicalAnalysis.Indicators;

public class EmaResult : ValueObject
{
    public EmaResult(Guid assetId, int period, decimal value, DateTime timestamp)
    {
        if (assetId == Guid.Empty)
            throw new ArgumentException("AssetId is required");

        if (period <= 0)
            throw new ArgumentException("Period must be greater than zero");

        if (value <= 0)
            throw new ArgumentException("Value must be greater than zero");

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