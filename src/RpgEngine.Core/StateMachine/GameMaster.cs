namespace RpgEngine.Core;

public class GameMaster(GameState initialState, IActorFactory actorFactory)
{
    internal GameState currentState = initialState;
    internal IActorFactory actorFactory = actorFactory;
    internal Dictionary<Guid, IActor> actors = new Dictionary<Guid, IActor>();

    public GameState Step()
    {
        var currentActorGuid = currentState.TurnOrder[currentState.CurrentTurnIndex];

        foreach (var guid in currentActorGuid)
        {
            if(!actors.TryGetValue(guid, out IActor? currentActor))
            {
                currentActor = actorFactory.CreateActor(
                currentState.EntityLookup[guid],
                currentState.EntityLookup[guid].ActorType
                );
                actors[guid] = currentActor;
            }

            var availableMoves = currentActor.GetAvailableMoves(currentState);
            var selectedMove = currentActor.SelectMove(availableMoves, currentState);

            currentState = selectedMove.Execute(currentState);
        }

        return currentState.IncrementTurn();
    }

    public void StepFor(int steps)
    {
        for (int i = 0; i < steps; i++)
        {
            Step();
        }
    }
}
