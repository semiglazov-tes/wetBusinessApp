using System.Text;

namespace WetBusinessApp.Presentation;

/// <summary>
/// Минимальный загрузчик .env без внешних зависимостей.
/// Читает KEY=VALUE и кладёт их в Environment variables (если ключ ещё не задан).
/// </summary>
public static class EnvLoader
{
    public static void LoadFromNearestEnvFile(string envFileName = ".env")
    {
        var envPath = FindUp(envFileName);
        if (envPath == null) return;

        Load(envPath);
    }

    private static string? FindUp(string fileName)
    {
        var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        for (var i = 0; i < 10 && dir != null; i++)
        {
            var candidate = Path.Combine(dir.FullName, fileName);
            if (File.Exists(candidate))
                return candidate;
            dir = dir.Parent;
        }
        return null;
    }

    private static void Load(string envFilePath)
    {
        foreach (var rawLine in File.ReadAllLines(envFilePath, Encoding.UTF8))
        {
            var line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;
            if (line.StartsWith("#")) continue;

            var idx = line.IndexOf('=');
            if (idx <= 0) continue;

            var key = line.Substring(0, idx).Trim();
            var value = line.Substring(idx + 1).Trim();

            // поддержим простое снятие кавычек
            if (value.Length >= 2 &&
                ((value.StartsWith("\"") && value.EndsWith("\"")) ||
                 (value.StartsWith("'") && value.EndsWith("'"))))
            {
                value = value.Substring(1, value.Length - 2);
            }

            if (string.IsNullOrWhiteSpace(key)) continue;

            // Не перетираем переменные, заданные окружением/CI.
            if (Environment.GetEnvironmentVariable(key) != null) continue;

            Environment.SetEnvironmentVariable(key, value);
        }
    }
}


