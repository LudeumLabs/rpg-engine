namespace RpgEngine.Core;

public class GameMaster<TMoveData> where TMoveData : IMoveData
{
    private GameState currentState;
    private PriorityQueue<Actor<TMoveData>, int> turnQueue;
    public uint MaxTurns { get; set; } = 1000;
    public uint CurrentTurn { get; private set; } = 0;

    public GameMaster(GameState initialState)
    {
        currentState = initialState;
        turnQueue = new PriorityQueue<Actor<TMoveData>, int>();
        InitializeTurnQueue();
    }

    void InitializeTurnQueue()
    {
        foreach (var actor in currentState.Entities.OfType<Actor<TMoveData>>())
        {
            turnQueue.Enqueue(actor, actor.Stats.GetStatistic("Speed").Value);
        }
    }

    public GameState Step()
    {
        if (turnQueue.Count == 0)
        {
            throw new InvalidOperationException("No actors left to take a turn.");
        }

        CurrentTurn++;
        if (CurrentTurn > MaxTurns)
        {
            throw new InvalidOperationException("Maximum number of turns exceeded.");
        }

        var currentActor = turnQueue.Dequeue();
        var availableMoves = currentActor.GetAvailableMoves(currentState);
        var selectedMove = currentActor.SelectMove(availableMoves, currentState);
        var gameState = selectedMove.Execute(currentState);
        currentState = gameState;

        if (currentActor.Stats.GetStatistic("Health").Value > 0)
        {
            turnQueue.Enqueue(currentActor, currentActor.Stats.GetStatistic("Speed").Value + turnQueue.Count);
        }

        return currentState;
    }

    public void StepFor(int steps)
    {
        for (int i = 0; i < steps; i++)
        {
            Step();
            Console.WriteLine($"Turn {CurrentTurn} completed.");
            Console.WriteLine($"{currentState}");
        }
    }
}