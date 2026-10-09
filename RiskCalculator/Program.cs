namespace RiskCalculator;

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, Trader!");

        Console.WriteLine("Stock price: ");
        decimal stockPrice = decimal.Parse(Console.ReadLine());
        if (stockPrice <= 0) 
        {
            throw new ArgumentException("Stock price must be greater than 0");
        }

        Console.WriteLine("Stop loss: ");
        decimal stopLoss = decimal.Parse(Console.ReadLine());
        if (stopLoss <= 0)
        {
            throw new ArgumentException("Stop loss must be greater than 0");
        }
        if (stockPrice <= stopLoss)
        {
            throw new ArgumentException("Stock price must be greater than Stop loss");
        }

        Console.WriteLine("Account balance: ");
        decimal accountBalance = decimal.Parse(Console.ReadLine());
        if (accountBalance <= 0)
        {
            throw new ArgumentException("Account balance must be greater than 0");
        }

        Console.WriteLine("Risk(%): ");
        decimal riskPercentage = decimal.Parse(Console.ReadLine());
        if (riskPercentage <= 0 || riskPercentage > 100)
        {
            throw new ArgumentException("Risk must be between 0 and 100");
        }

        RiskCalculator calculator = new RiskCalculator();

        RiskCalculatorResult result = calculator.Calculate(stockPrice, stopLoss, accountBalance, riskPercentage);

        Console.WriteLine($"Maximum Risk: ${result.MaxRiskAmount}");
        Console.WriteLine($"Risk per Share: ${result.RiskPerShare}");
        Console.WriteLine($"Shares to Buy: {result.SharesToBuy}");
        Console.WriteLine($"Position Value: ${result.PositionValue}");
    }
}