namespace RpgEngine.Core;

[Serializable]
public abstract class Entity
{
    public Guid Id { get; init; }
    public StatBlock Stats { get; init; } = new StatBlock();
    public List<Entity> Children { get; init; } = [];

    public Entity(params Statistic[] stats)
        : this(Guid.NewGuid(), stats) { }

    Entity(Guid id, params Statistic[] stats)
    {
        Id = id;
        Stats.Statistics = stats.ToDictionary(s => s.Name, s => s);
    }
}
