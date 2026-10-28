
using MarketMind.Domain.TechnicalAnalysis.Enums;

namespace MarketMind.Domain.TechnicalAnalysis.Results;

public class TrendAnalysisResult
{
    public Guid AssetId { get; }
    public TrendDirection Direction { get; }
    public decimal Ema20 { get; }
    public decimal Ema50 { get; }
    public decimal Ema200 { get; }
    public DateTime Timestamp { get; }

    public TrendAnalysisResult(
        Guid assetId,
        TrendDirection direction,
        decimal ema20,
        decimal ema50,
        decimal ema200,
        DateTime timestamp)
    {
        if (assetId == Guid.Empty)
        {
            throw new ArgumentException(
                "AssetId cannot be empty.",
                nameof(assetId));
        }

        if (!Enum.IsDefined(direction))
        {
            throw new ArgumentOutOfRangeException(
                nameof(direction),
                "Invalid trend direction.");
        }

        if (ema20 <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ema20),
                "EMA20 must be greater than zero.");
        }

        if (ema50 <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ema50),
                "EMA50 must be greater than zero.");
        }

        if (ema200 <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ema200),
                "EMA200 must be greater than zero.");
        }

        if (timestamp == default)
        {
            throw new ArgumentException(
                "Timestamp cannot be default.",
                nameof(timestamp));
        }

        AssetId = assetId;
        Direction = direction;
        Ema20 = ema20;
        Ema50 = ema50;
        Ema200 = ema200;
        Timestamp = timestamp;
    }
}
