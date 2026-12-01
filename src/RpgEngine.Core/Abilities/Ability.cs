namespace RpgEngine.Core;

public abstract class Ability(string name, string description)
{
    public string Name { get; init; } = name;
    public string Description { get; init; } = description;

    public abstract void Execute(Entity user, Entity target);
}