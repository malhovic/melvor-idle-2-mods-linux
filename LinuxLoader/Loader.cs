using System.Reflection;
using Godot;

namespace MelvorModLoader;

/// <summary>Loads mods and dispatches their frame callbacks.</summary>
public static class Loader
{
    // Mod Viewer uses this field to discover panels without a registered hotkey.
    static readonly List<(ModContext Owner, Action Handler)> s_frame = new();
    static readonly List<string> Loaded = new();
    static SceneTree _tree = null!;

    public static string Version => Bootstrap.Version;
    public static IReadOnlyList<string> LoadedMods => Loaded;

    internal static void Begin() => Callable.From(Start).CallDeferred();

    static void Start()
    {
        try
        {
            _tree = (SceneTree)Engine.GetMainLoop();
            LoadMods();
            _tree.ProcessFrame += EveryFrame;
            Log.Write($"{Loaded.Count} mod(s) loaded");
        }
        catch (Exception error)
        {
            Log.Write("Loader ERROR: " + error);
        }
    }

    static void LoadMods()
    {
        if (!Directory.Exists(Bootstrap.ModsDir))
        {
            Log.Write("No mods folder: " + Bootstrap.ModsDir);
            return;
        }

        var files = new List<string>(Directory.GetFiles(Bootstrap.ModsDir, "*.dll"));
        foreach (string directory in Directory.GetDirectories(Bootstrap.ModsDir))
            files.AddRange(Directory.GetFiles(directory, "*.dll"));
        files.Sort(StringComparer.OrdinalIgnoreCase);

        foreach (string file in files)
            Bootstrap.AddProbeDir(Path.GetDirectoryName(file)!);

        foreach (string file in files)
        {
            try
            {
                Assembly assembly = Bootstrap.Alc.LoadFromAssemblyPath(Path.GetFullPath(file));
                foreach (Type type in assembly.GetTypes().Where(type =>
                             typeof(IMod).IsAssignableFrom(type) && !type.IsAbstract && !type.IsInterface))
                {
                    string name = assembly.GetName().Name ?? Path.GetFileNameWithoutExtension(file);
                    var mod = (IMod)Activator.CreateInstance(type)!;
                    mod.OnLoad(new ModContext(name, Path.GetDirectoryName(file)!, _tree));
                    Loaded.Add(name);
                    Log.Write($"Mod loaded: {name} ({Path.GetFileName(file)})");
                }
            }
            catch (Exception error)
            {
                Exception shown = error is ReflectionTypeLoadException { LoaderExceptions.Length: > 0 } many
                    ? many.LoaderExceptions[0]!
                    : error;
                Log.Write($"Mod FAILED: {Path.GetFileName(file)} -> {shown}");
            }
        }
    }

    internal static void AddFrameHandler(ModContext owner, Action handler) =>
        s_frame.Add((owner, handler));

    internal static void RemoveFrameHandler(Action handler) =>
        s_frame.RemoveAll(entry => entry.Handler == handler);

    static void EveryFrame()
    {
        if (_tree.Paused) return;
        Hotkeys.OnFrame();

        for (int index = 0; index < s_frame.Count; index++)
        {
            try
            {
                s_frame[index].Handler();
            }
            catch (Exception error)
            {
                s_frame[index].Owner.Log("Frame handler stopped after an error: " + error);
                s_frame.RemoveAt(index--);
            }
        }
    }
}
