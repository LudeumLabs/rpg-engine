namespace RpgEngine.Core;

public class GameMaster(GameState initialState, IActorFactory actorFactory)
{
    private GameState currentState = initialState;

    public GameState CurrentState => currentState;

    public GameState Step()
    {
        if (currentState.TurnOrder.Count == 0)
        {
            throw new InvalidOperationException("No turns are configured.");
        }

        var turnGroup = currentState.TurnOrder[
            currentState.CurrentTurnIndex % currentState.TurnOrder.Count
        ];
        var nextState = currentState;

        foreach (var guid in turnGroup)
        {
            var entity = nextState.EntityLookup[guid];
            var actor = actorFactory.CreateActor(entity, entity.ActorType);
            var availableMoves = actor.GetAvailableMoves(nextState);
            var selectedMove = actor.SelectMove(availableMoves, nextState);
            nextState = selectedMove.Execute(nextState);
        }

        currentState = nextState.IncrementTurn();
        return currentState;
    }

    public void StepFor(int steps)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(steps);
        for (var i = 0; i < steps; i++)
        {
            Step();
        }
    }
}
