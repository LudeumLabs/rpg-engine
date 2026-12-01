namespace RpgEngine.Core;

[Serializable]
public struct Statistic(string name, long value)
{
    public string Name { get; set; } = name;
    public long Value { get; set; } = value;
}