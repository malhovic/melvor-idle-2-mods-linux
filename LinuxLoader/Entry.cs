using System.Runtime.InteropServices;

namespace GodotPlugins.Game;

// Godot calls this exported symbol because override.cfg changes the managed assembly name.
internal static class Main
{
    [UnmanagedCallersOnly(EntryPoint = "godotsharp_game_main_init")]
    private static byte InitializeFromGameProject(nint godotDllHandle, nint outManagedCallbacks,
        nint unmanagedCallbacks, int unmanagedCallbacksSize)
    {
        try
        {
            MelvorModLoader.Bootstrap.Run(
                godotDllHandle, outManagedCallbacks, unmanagedCallbacks, unmanagedCallbacksSize);
            return 1;
        }
        catch (Exception error)
        {
            MelvorModLoader.Log.Failure("STARTUP ERROR: " + error);
            return 0;
        }
    }
}
