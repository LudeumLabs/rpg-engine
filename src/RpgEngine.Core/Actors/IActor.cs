namespace RpgEngine.Core;

public interface IActor
{
    Entity Entity { get; }
    IEnumerable<IMove> GetAvailableMoves(GameState gameState);
    IMove SelectMove(IEnumerable<IMove> availableMoves, GameState gameState);
}