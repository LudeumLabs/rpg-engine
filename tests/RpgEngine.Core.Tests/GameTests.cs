namespace RpgEngine.Core.Tests;

[TestOf(typeof(Entity))]
public class EntityTests
{
    [Test]
    public void Test1()
    {
        var player1 = new Entity(new StatBlock(new Statistic("Health", 100)), [], [], ["Actor"]);

        var player2 = new Entity(new StatBlock(new Statistic("Health", 100)), [], [], ["Actor"]);

        var gameState = new GameState(
            [player1, player2],
            new[] { new[] { player1.Id }, new[] { player2.Id } },
            0
        );

        var gameMaster = new GameMaster(gameState, new TestActorFactory());

        gameMaster.StepFor(10);
        Assert.That(
            gameMaster.CurrentState.EntityLookup[player1.Id].Stats.GetStatistic("Health").Value,
            Is.EqualTo(50)
        );
        Assert.That(
            gameMaster.CurrentState.EntityLookup[player2.Id].Stats.GetStatistic("Health").Value,
            Is.EqualTo(50)
        );
        Assert.That(gameMaster.CurrentState.CurrentTurnIndex, Is.EqualTo(10));
    }

    [Test]
    public void ActorFactoryReceivesTheLatestEntityState()
    {
        var player = new Entity(new StatBlock(new Statistic("Health", 100)), [], [], ["Actor"]);
        var actorFactory = new TestActorFactory();
        var gameMaster = new GameMaster(
            new GameState(
                [player],
                [
                    [player.Id]
                ],
                0
            ),
            actorFactory
        );

        gameMaster.StepFor(2);

        Assert.That(actorFactory.ObservedHealth, Is.EqualTo(new[] { 100, 90 }));
    }

    [Test]
    public void EqualStatesHaveEqualHashCodesRegardlessOfEntityOrder()
    {
        var first = new Entity(new StatBlock(), [], [], []);
        var second = new Entity(new StatBlock(), [], [], []);
        var firstState = new GameState(
            [first, second],
            new[] { new[] { first.Id }, new[] { second.Id } },
            0
        );
        var secondState = new GameState(
            [second, first],
            new[] { new[] { first.Id }, new[] { second.Id } },
            0
        );

        Assert.That(firstState, Is.EqualTo(secondState));
        Assert.That(firstState.GetHashCode(), Is.EqualTo(secondState.GetHashCode()));
    }
}

class TestActorFactory : IActorFactory
{
    public List<int> ObservedHealth { get; } = [];

    public IActor CreateActor(Entity entity, string actorType)
    {
        ObservedHealth.Add(entity.Stats.GetStatistic("Health").Value);
        return new TestActor { Entity = entity };
    }

    public IActor CreateActor(Entity entity, Type actorType)
    {
        ObservedHealth.Add(entity.Stats.GetStatistic("Health").Value);
        return new TestActor { Entity = entity };
    }
}

class TestActor : IActor
{
    public Entity Entity { get; init; }

    public IEnumerable<IMove> GetAvailableMoves(GameState gameState)
    {
        return new List<IMove>() { new TestMove("Test Move", new TestMoveData(Entity.Id)) };
    }

    public IMove SelectMove(IEnumerable<IMove> availableMoves, GameState gameState)
    {
        return availableMoves.First();
    }
}

class TestMove : IMove
{
    public string Name { get; init; }
    public IMoveData Data { get; init; }

    public TestMove(string name, IMoveData data)
    {
        Name = name;
        Data = data;
    }

    public GameState Execute(GameState gameState)
    {
        var targetEntity = gameState.EntityLookup[((TestMoveData)Data).target];
        var updatedEntity = targetEntity.WithStats(
            targetEntity.Stats.WithStatistic(
                new Statistic("Health", targetEntity.Stats.GetStatistic("Health").Value - 10)
            )
        );
        return gameState.WithEntity(updatedEntity);
    }
}

public class TestMoveData(Guid target) : IMoveData
{
    public Guid target { get; init; } = target;
}
