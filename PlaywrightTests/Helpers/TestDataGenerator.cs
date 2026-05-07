using System.Text.Json;

namespace PlaywrightTests.Helpers;

public static class TestDataGenerator
{
    private static readonly Random _random = new Random();
    private static readonly HashSet<string> _generatedIdentifiers = new HashSet<string>();
    private static dynamic _names;
    private static dynamic _relationshipManagers;

    static TestDataGenerator()
    {
        var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
        var projectRoot = Path.GetFullPath(Path.Combine(baseDirectory, "..", "..", ".."));
        var namesFilePath = Path.Combine(projectRoot, "testdata", "names.json");
        var relationshipManagersFilePath = Path.Combine(projectRoot, "testdata", "relationship_managers.json");
        
        if (!File.Exists(namesFilePath))
        {
            throw new FileNotFoundException($"names.json not found at {namesFilePath}");
        }
        
        if (!File.Exists(relationshipManagersFilePath))
        {
            throw new FileNotFoundException($"relationship_managers.json not found at {relationshipManagersFilePath}");
        }
        
        var namesJson = File.ReadAllText(namesFilePath);
        var relationshipManagersJson = File.ReadAllText(relationshipManagersFilePath);
        _names = JsonSerializer.Deserialize<dynamic>(namesJson) ?? throw new InvalidOperationException("Failed to deserialize names.json");
        _relationshipManagers = JsonSerializer.Deserialize<dynamic>(relationshipManagersJson) ?? throw new InvalidOperationException("Failed to deserialize relationship_managers.json");
    }


    public static string GetRandomFirstName()
    {
        var firstNames = new List<string>();
        foreach (var name in _names.GetProperty("firstNames").EnumerateArray())
        {
            firstNames.Add(name.GetString());
        }
        return firstNames[_random.Next(firstNames.Count)];
    }

    public static string GetRandomLastName()
    {
        var lastNames = new List<string>();
        foreach (var name in _names.GetProperty("lastNames").EnumerateArray())
        {
            lastNames.Add(name.GetString());
        }
        return lastNames[_random.Next(lastNames.Count)];
    }

    public static string GetRandomRelationshipManager()
    {
        var relationshipManagers = new List<string>();
        foreach (var name in _relationshipManagers.GetProperty("relationship_managers").EnumerateArray())
        {
            relationshipManagers.Add(name.GetString());
        }
        return relationshipManagers[_random.Next(relationshipManagers.Count)];
    }

    public static string GetRandomIdentifier()
    {
        const int minValue = 10000;
        const int maxExclusiveValue = 100000;

        lock (_generatedIdentifiers)
        {
            if (_generatedIdentifiers.Count >= maxExclusiveValue - minValue)
            {
                throw new InvalidOperationException("No unique 5 digit identifiers remain.");
            }

            string identifier;
            do
            {
                identifier = _random.Next(minValue, maxExclusiveValue).ToString();
            }
            while (!_generatedIdentifiers.Add(identifier));

            return identifier;
        }
    }    
}