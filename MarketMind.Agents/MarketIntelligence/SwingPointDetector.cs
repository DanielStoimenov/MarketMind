using MarketMind.Domain.MarketData;
using MarketMind.Domain.MarketData.Enums;

namespace MarketMind.Agents.MarketIntelligence;

public class SwingPointDetector
{
    public List<SwingPoint> Detect(IReadOnlyList<Candle> candles)
    {
        ArgumentNullException.ThrowIfNull(candles);

        var result = new List<SwingPoint>();

        if (candles.Count == 0)
            return result;

        var assetId = candles[0].AssetId;

        if (candles.Any(c => c.AssetId != assetId)) 
        { 
            throw new ArgumentException("All candles must belong to the same asset.");
        }

        var timeframe = candles[0].Timeframe;

        if (candles.Any(c => c.Timeframe != timeframe))
        {
            throw new ArgumentException("All candles must have the same timeframe.");
        }

        for (int i = 1; i < candles.Count; i++)
        {
            if (candles[i].Timestamp <= candles[i - 1].Timestamp)
            {     
                throw new ArgumentException("Candles must be ordered chronologically.");
            }
        }

        for (int i = 2; i < candles.Count - 2; i++)
        {
            var current = candles[i];

            bool isSwingHigh =
                current.High > candles[i - 1].High &&
                current.High > candles[i - 2].High &&
                current.High > candles[i + 1].High &&
                current.High > candles[i + 2].High;

            bool isSwingLow =
                current.Low < candles[i - 1].Low &&
                current.Low < candles[i - 2].Low &&
                current.Low < candles[i + 1].Low &&
                current.Low < candles[i + 2].Low;

            if (isSwingHigh && !isSwingLow)
            {
                result.Add(new SwingPoint(
                    current.AssetId,
                    current.Timestamp,
                    current.Timeframe,
                    current.High,
                    SwingPointType.High));
            }
            else if (isSwingLow && !isSwingHigh)
            {
                result.Add(new SwingPoint(
                    current.AssetId,
                    current.Timestamp,
                    current.Timeframe,
                    current.Low,
                    SwingPointType.Low));
            }
        }

        return result;
    }
}