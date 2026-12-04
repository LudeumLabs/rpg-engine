using System.Collections.ObjectModel;
using System.Text;

namespace RpgEngine.Core;

[Serializable]
public sealed class GameState : IEquatable<GameState>
{
    private readonly Entity[] entities;
    private readonly Guid[][] turnOrder;
    private readonly ReadOnlyCollection<Entity> readOnlyEntities;
    private readonly ReadOnlyCollection<IReadOnlyList<Guid>> readOnlyTurnOrder;
    private readonly ReadOnlyDictionary<Guid, Entity> entityLookup;

    public IReadOnlyCollection<Entity> Entities => readOnlyEntities;
    public IReadOnlyList<IReadOnlyList<Guid>> TurnOrder => readOnlyTurnOrder;
    public IReadOnlyDictionary<Guid, Entity> EntityLookup => entityLookup;
    public int CurrentTurnIndex { get; }

    public GameState(
        IEnumerable<Entity> entities,
        IEnumerable<IEnumerable<Guid>> turnOrder,
        int currentTurnIndex
    )
    {
        ArgumentNullException.ThrowIfNull(entities);
        ArgumentNullException.ThrowIfNull(turnOrder);
        ArgumentOutOfRangeException.ThrowIfNegative(currentTurnIndex);

        this.entities = entities.ToArray();
        var entityLookup = new Dictionary<Guid, Entity>();
        foreach (var entity in this.entities)
        {
            if (!entityLookup.TryAdd(entity.Id, entity))
            {
                throw new ArgumentException($"Duplicate entity ID '{entity.Id}'.", nameof(entities));
            }
        }

        this.turnOrder = turnOrder.Select(group => group.ToArray()).ToArray();
        foreach (var guid in this.turnOrder.SelectMany(group => group))
        {
            if (!entityLookup.ContainsKey(guid))
            {
                throw new ArgumentException(
                    $"Turn order references unknown entity ID '{guid}'.",
                    nameof(turnOrder)
                );
            }
        }

        this.entityLookup = new ReadOnlyDictionary<Guid, Entity>(entityLookup);
        readOnlyEntities = Array.AsReadOnly(this.entities);
        readOnlyTurnOrder = Array.AsReadOnly(
            this.turnOrder
                .Select(group => (IReadOnlyList<Guid>)Array.AsReadOnly(group))
                .ToArray()
        );
        CurrentTurnIndex = currentTurnIndex;
    }

    public GameState WithEntity(Entity entity)
    {
        var updatedEntities = entities.ToArray();
        var entityIndex = Array.FindIndex(updatedEntities, existing => existing.Id == entity.Id);
        if (entityIndex < 0)
        {
            throw new KeyNotFoundException($"Entity '{entity.Id}' is not in this game state.");
        }

        updatedEntities[entityIndex] = entity;
        return new GameState(updatedEntities, turnOrder, CurrentTurnIndex);
    }

    public GameState IncrementTurn()
    {
        return new GameState(entities, turnOrder, checked(CurrentTurnIndex + 1));
    }

    public bool Equals(GameState? other)
    {
        return other is not null
            && entities.ToHashSet().SetEquals(other.entities)
            && turnOrder.Length == other.turnOrder.Length
            && turnOrder
                .Zip(other.turnOrder)
                .All(pair => pair.First.SequenceEqual(pair.Second))
            && CurrentTurnIndex == other.CurrentTurnIndex;
    }

    public override bool Equals(object? obj)
    {
        return obj is GameState other && Equals(other);
    }

    public static bool operator ==(GameState? left, GameState? right)
    {
        return Equals(left, right);
    }

    public static bool operator !=(GameState? left, GameState? right)
    {
        return !(left == right);
    }

    public override int GetHashCode()
    {
        var entityHash = 0;
        foreach (var entity in entities)
        {
            entityHash += entity.GetHashCode();
        }

        var hash = new HashCode();
        hash.Add(entities.Length);
        hash.Add(entityHash);
        foreach (var group in turnOrder)
        {
            hash.Add(group.Length);
            foreach (var guid in group)
            {
                hash.Add(guid);
            }
        }
        hash.Add(CurrentTurnIndex);
        return hash.ToHashCode();
    }

    public override string ToString()
    {
        var builder = new StringBuilder();
        foreach (var entity in entities)
        {
            builder.AppendLine($"- {entity}");
        }
        return builder.ToString();
    }
}
