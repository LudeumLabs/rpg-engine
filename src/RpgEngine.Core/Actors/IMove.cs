namespace RpgEngine.Core;

public interface IMove
{
    string Name { get; init;}
    IMoveData Data { get; init; }
    GameState Execute(GameState gameState);
}