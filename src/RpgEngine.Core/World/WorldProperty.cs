namespace RpgEngine.Core;

[Serializable]
public struct WorldProperty(string name, object value)
{
    public string Name { get; set; } = name;
    public object Value { get; set; } = value;
}