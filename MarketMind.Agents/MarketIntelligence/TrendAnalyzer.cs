using MarketMind.Domain.TechnicalAnalysis.Enums;
using MarketMind.Domain.TechnicalAnalysis.Indicators;
using MarketMind.Domain.TechnicalAnalysis.Results;

namespace MarketMind.Agents.MarketIntelligence;

public class TrendAnalyzer
{
    public TrendAnalysisResult Analyze(
        EmaResult ema20,
        EmaResult ema50,
        EmaResult ema200
        )
    {
        ArgumentNullException.ThrowIfNull(ema20);
        ArgumentNullException.ThrowIfNull(ema50);
        ArgumentNullException.ThrowIfNull(ema200);

        if (ema20.AssetId != ema50.AssetId || ema20.AssetId != ema200.AssetId)
        {
            throw new ArgumentException("All EMA results must belong to the same asset.");
        }

        if (ema20.Period != 20)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ema20),
                "EMA20 result must have period 20.");
        }

        if (ema50.Period != 50)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ema50),
                "EMA20 result must have period 50.");
        }

        if (ema200.Period != 200)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ema200),
                "EMA20 result must have period 200.");
        }

        if (ema20.Timestamp != ema50.Timestamp || ema20.Timestamp != ema200.Timestamp)
        {
            throw new ArgumentException("All EMA results must have the same timestamp.");
        }

        TrendDirection direction;

        if (ema20.Value > ema50.Value && ema50.Value > ema200.Value)
        {
            direction = TrendDirection.Bullish;
        }
        else if (ema20.Value < ema50.Value && ema50.Value < ema200.Value)
        {
            direction = TrendDirection.Bearish;
        }
        else
        {
            direction = TrendDirection.Neutral;
        }

        return new TrendAnalysisResult(
            ema20.AssetId,
            direction,
            ema20.Value,
            ema50.Value,
            ema200.Value,
            ema20.Timestamp);
    }
}