namespace RpgEngine.Core;

[Serializable]
public struct Statistic(string name, int value)
{
    public string Name { get; init; } = name;
    public int Value { get; set; } = value;

    public override string ToString()
    {
        return $"Statistic(Name: {Name}, Value: {Value})";
    }
}