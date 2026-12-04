namespace RpgEngine.Core;

[Serializable]
public readonly record struct Statistic(string Name, int Value)
{
    public override string ToString()
    {
        return $"Statistic(Name: {Name}, Value: {Value})";
    }
}
