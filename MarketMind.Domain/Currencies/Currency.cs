using MarketMind.Domain.Common;

namespace MarketMind.Domain.Currencies;

public class Currency : ValueObject
{
    public Currency(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException("Currency is required");
        }

        if (code.Length != 3)
        {
            throw new ArgumentException("Invalid currency code");
        }

        if (!SupportedCurrencies.Contains(code))
        {
            throw new ArgumentException($"Unsupported currency: {code}");
        }

        Code = code.ToUpperInvariant();
    }

    public string Code { get; }

    private static readonly HashSet<string> SupportedCurrencies =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "USD", "EUR", "BGN", "GBP"
        };

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Code;
    }
}