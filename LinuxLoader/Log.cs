namespace MelvorModLoader;

/// <summary>Plain-text diagnostic log, replaced on each launch.</summary>
public static class Log
{
    static readonly object Gate = new();

    public static string FilePath { get; private set; } =
        Path.Combine(Path.GetTempPath(), "MelvorModLoader-linux.log");

    internal static void StartNewSession(string gameRoot)
    {
        foreach (string directory in new[] { gameRoot, Bootstrap.SupportDir(), Path.GetTempPath() })
        {
            try
            {
                Directory.CreateDirectory(directory);
                string path = Path.Combine(directory, "MelvorModLoader-linux.log");
                File.WriteAllText(path, string.Empty);
                FilePath = path;
                return;
            }
            catch
            {
                // Try the next writable location.
            }
        }
    }

    public static void Write(string message)
    {
        try
        {
            lock (Gate)
                File.AppendAllText(FilePath, $"[{DateTime.Now:HH:mm:ss}] {message}\n");
        }
        catch
        {
            // Logging must never stop the game.
        }
    }

    internal static void Failure(string message)
    {
        string line = $"[{DateTime.Now:HH:mm:ss}] {message}\n";
        foreach (string path in new[]
                 {
                     FilePath,
                     Path.Combine(Bootstrap.SupportDir(), "MelvorModLoader-linux.log"),
                     Path.Combine(Path.GetTempPath(), "MelvorModLoader-linux.log")
                 })
        {
            try
            {
                lock (Gate)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
                    File.AppendAllText(path, line);
                }
            }
            catch
            {
                // Try the remaining locations.
            }
        }
    }
}
