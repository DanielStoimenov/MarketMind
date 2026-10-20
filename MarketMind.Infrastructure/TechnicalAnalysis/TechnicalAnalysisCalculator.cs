using FacioQuo.Stock.Indicators;
using MarketMind.Application.TechnicalAnalysis;
using MarketMind.Domain.MarketData;
using MarketMind.Domain.MarketData.Enums;

namespace MarketMind.Infrastructure.TechnicalAnalysis;

public class TechnicalAnalysisCalculator : ITechnicalAnalysisCalculator
{
    public List<Domain.TechnicalAnalysis.Indicators.AtrResult> CalculateAtr(
        IReadOnlyList<Candle> candles,
        int period)
    {
        Guid assetId = ValidateCandles(candles, period);
        List<Bar> bars = ConvertToBars(candles);


        IReadOnlyList<FacioQuo.Stock.Indicators.AtrResult> results =
            bars.ToAtr(period);

        return results
            .Where(r => r.Atr.HasValue)
            .Select(r => new Domain.TechnicalAnalysis.Indicators.AtrResult(
                assetId,
                period,
                (decimal)r.Atr!.Value,
                r.Timestamp))
            .ToList();
    }

    public List<Domain.TechnicalAnalysis.Indicators.EmaResult> CalculateEma(
        IReadOnlyList<Candle> candles,
        int period)
    {
        Guid assetId = ValidateCandles(candles, period);
        List<Bar> bars = ConvertToBars(candles);

        IReadOnlyList<FacioQuo.Stock.Indicators.EmaResult> results =
            bars.ToEma(period);

        return results
            .Where(r => r.Ema.HasValue)
            .Select(r => new Domain.TechnicalAnalysis.Indicators.EmaResult(
                assetId,
                period,
                (decimal)r.Ema!.Value,
                r.Timestamp))
            .ToList();
    }

    public List<Domain.TechnicalAnalysis.Indicators.RsiResult> CalculateRsi(
        IReadOnlyList<Candle> candles,
        int period)
    {
        Guid assetId = ValidateCandles(candles, period);
        List<Bar> bars = ConvertToBars(candles);

        IReadOnlyList<FacioQuo.Stock.Indicators.RsiResult> results =
            bars.ToRsi(period);

        return results
            .Where(r => r.Rsi.HasValue)
            .Select(r => new Domain.TechnicalAnalysis.Indicators.RsiResult(
                assetId,
                period,
                (decimal)r.Rsi!.Value,
                r.Timestamp))
            .ToList();
    }


    private static Guid ValidateCandles(
        IReadOnlyList<Candle> candles,
        int period)
    {
        ArgumentNullException.ThrowIfNull(candles);

        if (candles.Count == 0)
            throw new ArgumentException(
                "Candles cannot be empty.", nameof(candles));

        if (period <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(period), "Period must be a positive number.");

        Guid assetId = candles[0].AssetId;
        Timeframe timeframe = candles[0].Timeframe;

        if (candles.Any(c => c.AssetId != assetId))
            throw new ArgumentException(
                "All candles must belong to the same asset.",
                nameof(candles));

        if (candles.Any(c => c.Timeframe != timeframe))
            throw new ArgumentException(
                "All candles must have the same timeframe.",
                nameof(candles));

        for (int i = 1; i < candles.Count; i++)
        {
            if (candles[i].Timestamp <= candles[i - 1].Timestamp)
            {
                throw new ArgumentException(
                    "Candles must have strictly increasing timestamps.",
                    nameof(candles));
            }
        }

        return assetId;
    }

    private static List<Bar> ConvertToBars(
        IReadOnlyList<Candle> candles)
    {
        return candles
            .Select(c => new Bar(
                Timestamp: c.Timestamp,
                Open: c.Open,
                High: c.High,
                Low: c.Low,
                Close: c.Close,
                Volume: c.Volume))
            .ToList();
    }
}