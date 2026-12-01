namespace RpgEngine.Core.Tests;

[TestOf(typeof(Entity))]
public class EntityTests
{
    [Test]
    public void Test1()
    {
        
        var player1 = new TestActor(
            Guid.NewGuid(),
            new StatBlock()
            {
                Statistics = new Dictionary<string, Statistic>()
                {
                    { "Health", new Statistic("Health", 100) },
                    { "Speed", new Statistic("Speed", 10) }
                }
            },
            new List<Ability>(),
            new List<Entity>()
        );

        var gameState = new GameState(player1);
        var gameMaster = new GameMaster<TestMoveData>(gameState);

        gameMaster.StartGame();
        Assert.That(player1.Stats.GetStatistic("Health").Value, Is.EqualTo(0));
        Assert.That(gameMaster.CurrentTurn, Is.EqualTo(10));
    }
}

class TestActor : Actor<TestMoveData>
{
    public TestActor(
        Guid id,
        StatBlock stats,
        List<Ability> abilities,
        List<Entity> children,
        Entity? parent = null
    )
        : base(id, stats, abilities, children, parent) { }

    public override List<IMove<TestMoveData>> GetAvailableMoves(GameState gameState)
    {
        return new List<IMove<TestMoveData>>()
        {
            new TestMove("Test Move", new TestMoveData(this))
        };
    }

    public override IMove<TestMoveData> SelectMove(
        List<IMove<TestMoveData>> availableMoves,
        GameState gameState
    )
    {
        return availableMoves.First();
    }
}

class TestMove : IMove<TestMoveData>
{
    public TestMove(string name, TestMoveData data)
    {
        Name = name;
        Data = data;
    }

    public string Name { get; init; }
    public TestMoveData Data { get; init; }

    public GameState Execute(GameState gameState)
    {
        Data.target.ReduceHealth(10);
        return gameState;
    }
}

public class TestMoveData : IMoveData
{
    public Actor<TestMoveData> target { get; private set; }

    public TestMoveData(Actor<TestMoveData> target)
    {
        this.target = target;
    }
}
