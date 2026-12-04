using System.Text;

namespace RpgEngine.Core;

[Serializable]
public readonly struct GameState : IEquatable<GameState>
{
    public readonly HashSet<Entity> Entities = [];
    public readonly List<Guid[]> TurnOrder = [];
    public readonly int CurrentTurnIndex = 0;

    [NonSerialized]
    public readonly Dictionary<Guid, Entity> EntityLookup = [];

    public GameState(Entity[] entities, List<Guid[]> turnOrder, int currentTurnIndex)
    {
        Entities = [.. entities];
        TurnOrder = [.. turnOrder];
        CurrentTurnIndex = currentTurnIndex;
        foreach (var entity in entities)
        {
            EntityLookup[entity.Id] = entity;
        }
    }

    public bool Equals(GameState other)
    {
        return Entities.SetEquals(other.Entities) &&
               TurnOrder.SequenceEqual(other.TurnOrder) &&
               CurrentTurnIndex == other.CurrentTurnIndex;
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
        foreach (var turn in TurnOrder)
        {
            foreach (var guid in turn)
            {
                hash = hash * 31 + guid.GetHashCode();
            }
        }

        hash = hash * 31 + CurrentTurnIndex.GetHashCode();

        return hash;
    }
}

public static class GameStateExtensions
{
    public static GameState IncrementTurn(this GameState s)
    {
        return new GameState([.. s.Entities], s.TurnOrder, s.CurrentTurnIndex+1);
    }
}
