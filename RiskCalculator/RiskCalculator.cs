namespace RiskCalculator;

public class RiskCalculator
{
    public RiskCalculatorResult Calculate(decimal stockPrice, decimal stopLoss, decimal accountBalance, decimal riskPercentage)
    {
        var maxRiskAmount = accountBalance * riskPercentage / 100;
        var riskOfSingleShare = stockPrice - stopLoss;

        //Shares by Risk = MaxRisk / RiskPerShare
        //Shares by Balance = Balance / StockPrice
        //Shares to Buy = MIN(Shares by Risk, Shares by Balance)

        var sharesToBuy = (int)Math.Floor(maxRiskAmount / riskOfSingleShare);
        var positionValue = sharesToBuy * stockPrice;

        return new RiskCalculatorResult
        {
            MaxRiskAmount = maxRiskAmount,
            RiskPerShare = riskOfSingleShare,
            SharesToBuy = sharesToBuy,
            PositionValue = positionValue
        };
    }
}