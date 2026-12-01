namespace RpgEngine.Core;

public abstract class Ability
{
    public string Name { get; init; }
    public string Description { get; init; }

    protected Ability(string name, string description)
    {
        Name = name;
        Description = description;
    }

    public abstract void Execute(Entity user, Entity target);
}