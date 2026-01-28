using System.Text.Json;

namespace Core;

public static class Config
{
    private static readonly Dictionary<string, JsonElement> _configs = new();

    static Config()
    {
        var baseDir = AppContext.BaseDirectory;
        var configDir = Path.Combine(baseDir, "config");

        if (!Directory.Exists(configDir))
            throw new Exception($"Config directory not found: {configDir}");

        foreach (var file in Directory.GetFiles(configDir, "*.json"))
        {
            var key = Path.GetFileNameWithoutExtension(file);
            var json = File.ReadAllText(file);
            var doc = JsonDocument.Parse(json);

            _configs[key] = doc.RootElement.Clone();
        }
    }

    public static JsonElement Get(string name)
    {
        if (!_configs.TryGetValue(name, out var value))
            throw new Exception($"Config not found: {name}");

        return value;
    }
}
