namespace MarketMind.Domain.Common;

public abstract class ValueObject
{
    protected abstract IEnumerable<object> GetEqualityComponents();

    public override bool Equals(object? obj)
    {
        if (obj == null || GetType() != obj.GetType())
        { 
            return false;
        }

        if (obj is not ValueObject valueObject)
        { 
            return false;
        }

        return GetEqualityComponents().SequenceEqual(valueObject.GetEqualityComponents());
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();

        foreach (var component in GetEqualityComponents()) 
        {
            hash.Add(component);
        }

        return hash.ToHashCode();
    }

}