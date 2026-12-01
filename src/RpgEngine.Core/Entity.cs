namespace RpgEngine.Core;

public class Entity
{
    Guid Id { get; set; }
    StatBlock Stats { get; set; } = new StatBlock();

    public Entity()
    {
        Id = Guid.NewGuid();
    }
}
