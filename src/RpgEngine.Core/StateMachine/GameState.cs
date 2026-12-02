using System.Text;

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

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("GameState:");
        foreach (var entity in Entities)
        {
            sb.AppendLine($"- {entity}");
        }
        return sb.ToString();
    }
}
