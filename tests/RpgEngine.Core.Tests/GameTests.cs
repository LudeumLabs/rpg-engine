namespace RpgEngine.Core.Tests;

[TestOf(typeof(Entity))]
public class EntityTests
{
    [Test]
    public void Test1()
    {
        var player1 = new Entity(
            new StatBlock(new Statistic("Health", 100)),
            [],
            [],
            ["Actor"]
        );

        var player2 = new Entity(
            new StatBlock(new Statistic("Health", 100)),
            [],
            [],
            ["Actor"]
        );

        var gameState = new GameState(
            [player1, player2],
            [[player1.Id], [player2.Id]],
            0
        );
        
        var gameMaster = new GameMaster(gameState, new TestActorFactory());

        gameMaster.StepFor(10);
        Assert.That(player1.Stats.GetStatistic("Health").Value, Is.Zero);
        Assert.That(player2.Stats.GetStatistic("Health").Value, Is.Zero);
    }
}

class TestActorFactory : IActorFactory
{
    public IActor CreateActor(Entity entity, string actorType)
    {
        return new TestActor { Entity = entity };
    }

    public IActor CreateActor(Entity entity, Type actorType)
    {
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
        targetEntity.Stats.Statistics["Health"] = new Statistic(
            "Health",
            targetEntity.Stats.GetStatistic("Health").Value - 10
        );
        return gameState;
    }
}

public class TestMoveData(Guid target) : IMoveData
{
    public Guid target { get; init; } = target;
}
