using MarketMind.Domain.Currencies;

namespace MarketMind.Domain.Assets;

public class Asset
{
    public Asset(string name, string symbol, AssetType type, Currency currency)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required");
        }

        if (string.IsNullOrWhiteSpace(symbol))
        {
            throw new ArgumentException("Symbol is required");
        }

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentException($"Unsupported type: {type}");
        }

        Id = Guid.NewGuid();
        Name = name;
        Symbol = symbol;
        Type = type;
        Currency = currency;
        CreatedAt = DateTime.UtcNow;
    }

    public Guid Id { get; }
    public string Name { get; }
    public string Symbol { get; }
    public AssetType Type { get; }
    public Currency Currency { get; } 
    public DateTime CreatedAt { get; }
}