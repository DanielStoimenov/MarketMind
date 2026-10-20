using MarketMind.Domain.MarketData;
using MarketMind.Domain.TechnicalAnalysis.Indicators;

namespace MarketMind.Application.TechnicalAnalysis;

public interface ITechnicalAnalysisCalculator
{
    List<EmaResult> CalculateEma(IReadOnlyList<Candle> candles, int period);

    List<RsiResult> CalculateRsi(IReadOnlyList<Candle> candles, int period);

    List<AtrResult> CalculateAtr(IReadOnlyList<Candle> candles, int period);
}