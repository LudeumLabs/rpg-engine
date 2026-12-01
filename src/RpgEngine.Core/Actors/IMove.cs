namespace RpgEngine.Core;

public interface IMove<TData> where TData : IMoveData
{
    string Name { get; init;}
    TData Data { get; init; }
    GameState Execute(GameState gameState);
}

public interface IMoveData
{
    // Define properties or methods that provide additional data for the move execution
}