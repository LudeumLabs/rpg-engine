namespace RpgEngine.Core;

[Serializable]
public readonly struct StatBlock(params Statistic[] statistics)
{
    public Dictionary<string, Statistic> Statistics { get; init; } = statistics.ToDictionary(s => s.Name);

    public Statistic GetStatistic(string name)
    {
        if (Statistics.TryGetValue(name, out var stat))
        {
            return stat;
        }
        throw new KeyNotFoundException($"Statistic '{name}' not found.");
    }

    public override string ToString()
    {
        return $"StatBlock(Statistics: [{string.Join(", ", Statistics.Values)}])";
    }
}