namespace Warehouse.Extension
{
    public static class MyHumanizer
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

        public static string GetTableName<T>()
        {
            string name = typeof(T).Name;

            // 1. Check for irregular exceptions first
            if (Exceptions.TryGetValue(name, out var plural))
            {
                return plural;
            }

            // 2. Handle 'y' to 'ies' (e.g., Category -> Categories)
            if (name.EndsWith("y", StringComparison.OrdinalIgnoreCase))
            {
                return name.Substring(0, name.Length - 1) + "ies";
            }

            // 3. Handle 's', 'x', 'ch', 'sh' (e.g., Bus -> Buses)
            if (name.EndsWith("s", StringComparison.OrdinalIgnoreCase) ||
                name.EndsWith("x", StringComparison.OrdinalIgnoreCase) ||
                name.EndsWith("ch", StringComparison.OrdinalIgnoreCase))
            {
                return name + "es";
            }

            // 4. Default: just add 's'
            return name + "s";
        }
    }
}
