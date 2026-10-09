using MarketMind.Domain.Common;
using MarketMind.Domain.MarketData.Enums;

namespace MarketMind.Domain.MarketData;

public class SupportResistanceZone : ValueObject
{
    public SupportResistanceZone(Guid assetId, Timeframe timeframe, decimal lowerBound, decimal upperBound, SupportResistanceType type)
    {
        if (assetId == Guid.Empty)
            throw new ArgumentException("AssetId is required");

        if (!Enum.IsDefined(timeframe))
            throw new ArgumentException($"Unsupported timeframe: {timeframe}");

        if (!Enum.IsDefined(type))
            throw new ArgumentException($"Unsupported type: {type}");

        if (lowerBound <= 0)
            throw new ArgumentException("LowerBound must be greater than zero");

        if (upperBound <= 0)
            throw new ArgumentException("UpperBound must be greater than zero");

        if (lowerBound >= upperBound)
            throw new ArgumentException("UpperBound must be greater than LowerBound");

        AssetId = assetId;
        Timeframe = timeframe;
        LowerBound = lowerBound;
        UpperBound = upperBound;
        Type = type;
    }

    public Guid AssetId { get; }
    public Timeframe Timeframe { get; }
    public decimal LowerBound { get; }
    public decimal UpperBound { get; }
    public SupportResistanceType Type { get; }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return AssetId;
        yield return Timeframe;
        yield return LowerBound;
        yield return UpperBound;
        yield return Type;
    }
}