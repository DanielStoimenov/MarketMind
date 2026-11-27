using MarketMind.Domain.MarketData.Enums;
using MarketMind.Domain.TechnicalAnalysis.Enums;

namespace MarketMind.Domain.TechnicalAnalysis.MarketStructure;

public class MarketStructureState
{
    public Guid Id { get; }
    public Guid AssetId { get; }
    public Timeframe Timeframe { get; }
    public TrendDirection Direction { get; private set; }
    public StructuralLevel? ActiveSwingHigh { get; private set; }
    public StructuralLevel? ActiveSwingLow { get; private set; }

    public MarketStructureState(Guid assetId, Timeframe timeframe)
    {
        if (assetId == Guid.Empty)
            throw new ArgumentException("AssetId is required", nameof(assetId));

        if (!Enum.IsDefined(timeframe))
            throw new ArgumentException($"Unsupported timeframe: {timeframe}", nameof(timeframe));

        Id = Guid.NewGuid();
        AssetId = assetId;
        Timeframe = timeframe;
        Direction = TrendDirection.Neutral;
    }

    public bool IsReadyForAnalysis =>
        Direction != TrendDirection.Neutral &&
        ActiveSwingHigh is not null &&
        ActiveSwingLow is not null;

    private readonly List<MarketStructureBreak> _breaks = [];

    public IReadOnlyCollection<MarketStructureBreak> Breaks =>
        _breaks.AsReadOnly();

    public void InitializeDirection(TrendDirection direction)
    {
        if (Direction != TrendDirection.Neutral) 
        {
            throw new InvalidOperationException("Direction can only be initialized when it is Neutral.");
        }

        if (!Enum.IsDefined(direction) || direction == TrendDirection.Neutral)
        {
            throw new ArgumentException($"Unsupported initial direction: {direction}", nameof(direction));
        }

        Direction = direction;
    }

    public void ChangeDirection(TrendDirection direction)
    {
        if (Direction == TrendDirection.Neutral) 
        {
            throw new InvalidOperationException("Direction must be initialized before it can be changed.");
        }

        if (!Enum.IsDefined(direction))
        { 
            throw new ArgumentException($"Unsupported direction: {direction}", nameof(direction));
        }

        if (direction == Direction) 
        {
            throw new InvalidOperationException("New direction must be different from the current direction.");
        }

        Direction = direction;

        if (direction == TrendDirection.Neutral)
        {
            ActiveSwingHigh = null;
            ActiveSwingLow = null;
        }
    }
}