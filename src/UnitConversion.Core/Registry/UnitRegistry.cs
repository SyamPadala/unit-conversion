namespace UnitConversion.Core.Registry;

using Models;

public class UnitRegistry
{
    private readonly Dictionary<string, UnitDefinition> _units;

    public UnitRegistry(IEnumerable<UnitConfig> configs)
    {
        _units = configs.ToDictionary(
            keySelector:     c => c.Name,
            elementSelector: c => MapToDefinition(c),
            comparer:        StringComparer.OrdinalIgnoreCase);
    }

    private static UnitDefinition MapToDefinition(UnitConfig config)
    {
        if (!Enum.TryParse<UnitCategory>(config.Category, ignoreCase: true, out var category))
            throw new InvalidOperationException(
                $"Unknown category '{config.Category}' for unit '{config.Name}' in units.json. " +
                $"Valid categories are: {string.Join(", ", Enum.GetNames<UnitCategory>())}.");

        return new UnitDefinition(config.Name, category, config.Factor, config.Offset);
    }

    public bool TryGetUnit(string name, out UnitDefinition? unit) =>
        _units.TryGetValue(name, out unit);

    public IEnumerable<UnitDefinition> GetAll() => _units.Values;
}
