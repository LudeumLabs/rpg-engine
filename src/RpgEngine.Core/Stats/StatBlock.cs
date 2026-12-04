using System.Collections.ObjectModel;

namespace RpgEngine.Core;

[Serializable]
public readonly struct StatBlock : IEquatable<StatBlock>
{
    private readonly Dictionary<string, Statistic>? statistics;
    private readonly IReadOnlyDictionary<string, Statistic>? readOnlyStatistics;

    public IReadOnlyDictionary<string, Statistic> Statistics =>
        readOnlyStatistics ?? EmptyStatistics;

    private static IReadOnlyDictionary<string, Statistic> EmptyStatistics { get; } =
        new ReadOnlyDictionary<string, Statistic>(new Dictionary<string, Statistic>());

    public StatBlock(params Statistic[] statistics)
    {
        this.statistics = statistics.ToDictionary(s => s.Name);
        readOnlyStatistics = new ReadOnlyDictionary<string, Statistic>(this.statistics);
    }

    private StatBlock(Dictionary<string, Statistic> statistics)
    {
        this.statistics = statistics;
        readOnlyStatistics = new ReadOnlyDictionary<string, Statistic>(this.statistics);
    }

    public Statistic GetStatistic(string name)
    {
        if (Statistics.TryGetValue(name, out var stat))
        {
            return stat;
        }
        throw new KeyNotFoundException($"Statistic '{name}' not found.");
    }

    public StatBlock WithStatistic(Statistic statistic)
    {
        var updatedStatistics = new Dictionary<string, Statistic>(Statistics)
        {
            [statistic.Name] = statistic
        };
        return new StatBlock(updatedStatistics);
    }

    public bool Equals(StatBlock other)
    {
        return Statistics.Count == other.Statistics.Count
            && Statistics.All(pair =>
                other.Statistics.TryGetValue(pair.Key, out var value) && pair.Value == value
            );
    }

    public override bool Equals(object? obj)
    {
        return obj is StatBlock other && Equals(other);
    }

    public override int GetHashCode()
    {
        var hash = 0;
        foreach (var statistic in Statistics)
        {
            hash += HashCode.Combine(statistic.Key, statistic.Value);
        }
        return HashCode.Combine(Statistics.Count, hash);
    }

    public override string ToString()
    {
        return $"StatBlock(Statistics: [{string.Join(", ", Statistics.Values)}])";
    }
}
