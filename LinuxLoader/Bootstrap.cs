using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Loader;

namespace MelvorModLoader;

/// <summary>Starts the game's managed entry point, then loads mods.</summary>
internal static class Bootstrap
{
    const string GameAssembly = "GamesByMalcs.Melvor2";

    public const string ProductName = "Melvor Mod Loader for Linux";

    public static string LoaderDir = string.Empty;
    public static string GameRoot = string.Empty;
    public static string GameDataDir = string.Empty;
    public static string ModsDir = string.Empty;
    public static AssemblyLoadContext Alc = null!;

    static readonly List<string> ProbeDirs = new();

    public static string Version =>
        typeof(Bootstrap).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion ?? "unknown";

    public static string SupportDir()
    {
        string? custom = Environment.GetEnvironmentVariable("XDG_STATE_HOME");
        if (!string.IsNullOrWhiteSpace(custom)) return Path.Combine(custom, "MelvorModLoader");

        string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        if (home.Length == 0) home = Environment.GetEnvironmentVariable("HOME") ?? string.Empty;
        return Path.Combine(home, ".local", "state", "MelvorModLoader");
    }

    public static void Run(nint godotDllHandle, nint outManagedCallbacks,
        nint unmanagedCallbacks, int unmanagedCallbacksSize)
    {
        Assembly self = typeof(Bootstrap).Assembly;
        LoaderDir = Path.GetDirectoryName(Path.GetFullPath(self.Location))!;
        GameRoot = Path.GetDirectoryName(LoaderDir)!;
        ModsDir = PickModsDir();

        Log.StartNewSession(GameRoot);
        Log.Write($"{ProductName} {Version} starting (.NET {Environment.Version})");

        GameDataDir = LocateGameData();
        Log.Write($"Game data folder: {GameDataDir} ({RuntimeInformation.ProcessArchitecture})");
        Log.Write($"Mods folder: {ModsDir}");

        Alc = AssemblyLoadContext.GetLoadContext(self)!;
        AddProbeDir(GameDataDir);
        Alc.Resolving += Resolve;

        StartGodot(godotDllHandle, outManagedCallbacks, unmanagedCallbacks, unmanagedCallbacksSize);
        Log.Write("Game started");

        if (File.Exists(Path.Combine(GameRoot, "safe-mode")) ||
            File.Exists(Path.Combine(SupportDir(), "safe-mode")))
        {
            Log.Write("Safe mode: mods are disabled. Delete the safe-mode file to enable them.");
            return;
        }

        Loader.Begin();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void StartGodot(nint godotDllHandle, nint outManagedCallbacks,
        nint unmanagedCallbacks, int unmanagedCallbacksSize)
    {
        DllImportResolver resolver =
            new Godot.NativeInterop.GodotDllImportResolver(godotDllHandle).OnResolveDllImport;
        NativeLibrary.SetDllImportResolver(typeof(Godot.GodotObject).Assembly, resolver);
        Godot.NativeInterop.NativeFuncs.Initialize(unmanagedCallbacks, unmanagedCallbacksSize);
        Godot.Bridge.ManagedCallbacks.Create(outManagedCallbacks);
        Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(
            typeof(GamesByMalcs.Melvor2.Game).Assembly);
    }

    static string PickModsDir()
    {
        string? custom = Environment.GetEnvironmentVariable("MELVOR_MODLOADER_MODS");
        if (!string.IsNullOrWhiteSpace(custom))
        {
            try { return Path.GetFullPath(custom); }
            catch { return custom; }
        }

        return Path.Combine(GameRoot, "mods");
    }

    static string LocateGameData()
    {
        string expected = Path.Combine(GameRoot, "data_GamesByMalcs.Melvor2_linuxbsd_x86_64");
        if (File.Exists(Path.Combine(expected, GameAssembly + ".dll"))) return expected;

        string? fallback = null;
        foreach (string candidate in Directory.GetDirectories(GameRoot, "data_*"))
        {
            if (!File.Exists(Path.Combine(candidate, GameAssembly + ".dll"))) continue;
            if (candidate.EndsWith("_linuxbsd_x86_64", StringComparison.OrdinalIgnoreCase))
                return candidate;
            fallback ??= candidate;
        }

        return fallback ?? throw new DirectoryNotFoundException(
            $"The game's data folder was not found ({GameAssembly}.dll). " +
            "Install the loader into the Melvor Idle 2 game folder.");
    }

    public static void AddProbeDir(string directory)
    {
        if (!ProbeDirs.Contains(directory)) ProbeDirs.Add(directory);
    }

    static Assembly? Resolve(AssemblyLoadContext context, AssemblyName name)
    {
        foreach (string directory in ProbeDirs)
        {
            string path = Path.Combine(directory, name.Name + ".dll");
            if (File.Exists(path)) return context.LoadFromAssemblyPath(path);
        }

        return null;
    }
}
