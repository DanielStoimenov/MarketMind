using MarketMind.Domain.MarketData;

namespace MarketMind.Domain.TechnicalAnalysis.MarketStructure;

public class StructuralLevel
{
    public SwingPoint SwingPoint { get; }

    public bool IsBroken { get; private set; }

    public StructuralLevel(SwingPoint swingPoint)
    {
        SwingPoint = swingPoint
            ?? throw new ArgumentNullException(nameof(swingPoint));
    }

    public void MarkAsBroken()
    {
        IsBroken = true;
    }
}