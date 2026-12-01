namespace RpgEngine.Core;

public abstract class Actor<TMoveData> : Entity
    where TMoveData : IMoveData
{
    protected Actor(
        Guid id,
        StatBlock stats,
        List<Ability> abilities,
        List<Entity> children,
        Entity? parent = null
    )
        : base(id, stats, abilities, children, parent)

    {
        if (!stats.Statistics.TryGetValue("Health", out var healthStat))
        {
            stats.Statistics.TryAdd("Health", new Statistic("Health", 10));
        }

        if (!stats.Statistics.TryGetValue("Speed", out var speedStat))
        {
            stats.Statistics.TryAdd("Speed", new Statistic("Speed", 0));
        }
    }

    public abstract IMove<TMoveData> SelectMove(List<IMove<TMoveData>> availableMoves, GameState gameState);
    public abstract List<IMove<TMoveData>> GetAvailableMoves(GameState gameState);
    public void ReduceHealth(int amount)
    {
        if (Stats.Statistics.TryGetValue("Health", out var healthStat))
        {
            Stats.Statistics["Health"] = new Statistic("Health", healthStat.Value - amount);
        }
    }
}
