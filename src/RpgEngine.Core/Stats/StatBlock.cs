namespace RpgEngine.Core;

[Serializable]
public class StatBlock
{
    public Dictionary<string, Statistic> Statistics { get; set; } = [];
}