namespace UnitConversion.Core.Models;

public class UnitConfig
{
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public double Factor { get; set; }
    public double Offset { get; set; }
}
