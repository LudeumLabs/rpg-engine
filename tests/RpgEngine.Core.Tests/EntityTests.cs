namespace RpgEngine.Core.Tests;

[TestOf(typeof(Entity))]
public class EntityTests
{
    [Test]
    public void Test1()
    {
        Entity e = new( new Statistic("Health", 100), new Statistic("Mana", 50));
        Assert.That(e.Stats.Statistics, Has.Count.EqualTo(2));
    }
}
