namespace RpgEngine.Core;

[Serializable]
public class GameState
{
    public List<Entity> Entities { get; set; } = [];
    public World World { get; set; } = new World();
}