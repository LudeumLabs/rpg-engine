using System.Text;

namespace RpgEngine.Core;

[Serializable]
public readonly struct GameState : IEquatable<GameState>
{
    public HashSet<Entity> Entities { get; } = [];

    public GameState(params Entity[] entities)
    {
        Entities = [.. entities];
    }

    public bool Equals(GameState other)
    {
        return Entities.SetEquals(other.Entities);
    }

    public override bool Equals(object? obj)
    {
        return obj is GameState other && Equals(other);
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        foreach (var entity in Entities)
        {
            sb.AppendLine($"- {entity}");
        }
        return sb.ToString();
    }

    public static bool operator ==(GameState left, GameState right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(GameState left, GameState right)
    {
        return !(left == right);
    }

    public override int GetHashCode()
    {
        int hash = 17;
        foreach (var entity in Entities)
        {
            hash = hash * 31 + entity.GetHashCode();
        }
        return hash;
    }
}
