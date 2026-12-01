namespace RpgEngine.Core;

[Serializable]
public class GameState : IEquatable<GameState>
{
    public HashSet<Entity> Entities { get; set; } = [];

    public GameState(params Entity[] entities)
    {
        Entities = [.. entities];
    }

    public bool Equals(GameState? other)
    {
        if (other is null)
            return false;
        if (ReferenceEquals(this, other))
            return true;
        return Entities.SetEquals(other.Entities);
    }
}
