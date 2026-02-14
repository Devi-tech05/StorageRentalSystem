namespace Warehouse.Extension;

public static class Humanizer
{
    private static readonly Dictionary<string, string> Exceptions = new(StringComparer.OrdinalIgnoreCase)
    {
        { "Child", "Children" },
        { "Person", "People" },
        { "Mouse", "Mice" },
        { "Foot", "Feet" },
        { "Leaf", "Leaves" },
        { "Goose", "Geese" },
        { "Tooth", "Teeth" },
    };

    public static string ToPlural(this string word)
    {
        // 1. Check for irregular exceptions first
        if (Exceptions.TryGetValue(word, out var plural))
        {
            return plural;
        }

        // 2. Handle 'y' to 'ies' (e.g., Category -> Categories)
        if (word.EndsWith("y", StringComparison.OrdinalIgnoreCase))
        {
            return word.Substring(0, word.Length - 1) + "ies";
        }

        // 3. Handle 's', 'x', 'ch', 'sh' (e.g., Bus -> Buses)
        if (word.EndsWith("s", StringComparison.OrdinalIgnoreCase) ||
            word.EndsWith("x", StringComparison.OrdinalIgnoreCase) ||
            word.EndsWith("ch", StringComparison.OrdinalIgnoreCase))
        {
            return word + "es";
        }

        // 4. Default: just add 's'
        return word + "s";
    }
}