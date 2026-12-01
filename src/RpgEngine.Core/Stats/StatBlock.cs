namespace RpgEngine.Core;

[Serializable]
public class StatBlock
{
    public Dictionary<string, Statistic> Statistics { get; set; } = [];
    public Statistic GetStatistic(string name)
    {
        if (Statistics.TryGetValue(name, out var stat))
        {
            return stat;
        }
        throw new KeyNotFoundException($"Statistic '{name}' not found.");
    }
}