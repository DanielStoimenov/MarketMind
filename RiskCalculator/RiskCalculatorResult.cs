namespace RiskCalculator;

public class RiskCalculatorResult
{
    public decimal MaxRiskAmount { get; init; }
    public decimal RiskPerShare { get; init; }
    public int SharesToBuy { get; init; }
    public decimal PositionValue { get; init; }
}