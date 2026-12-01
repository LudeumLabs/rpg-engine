namespace RpgEngine.Core;

[Serializable]
public struct Statistic(string name, int value)
{
    public string Name { get; set; } = name;
    public int Value { get; set; } = value;
}