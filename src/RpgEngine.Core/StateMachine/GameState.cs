namespace RpgEngine.Core;

[Serializable]
public class GameState
{
    public List<Entity> Entities { get; set; } = [];
}