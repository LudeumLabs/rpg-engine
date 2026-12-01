namespace RpgEngine.Core;

public abstract class GameSystem
{
    public abstract GameState Update(GameState state);
}