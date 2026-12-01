namespace RpgEngine.Core;

[Serializable]
public class World
{
    public List<WorldProperty> Properties { get; set; } = new List<WorldProperty>();
}