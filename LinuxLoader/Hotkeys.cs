using Godot;

namespace MelvorModLoader;

public sealed class ModWindow
{
    readonly Action _toggle;

    internal ModWindow(string mod, string title, Action toggle, Key defaultKey)
    {
        Mod = mod;
        Title = title;
        _toggle = toggle;
        DefaultKey = defaultKey;
    }

    public string Mod { get; }
    public string Title { get; }
    internal Key DefaultKey { get; }
    internal bool WasDown { get; set; }

    public void Press()
    {
        try { _toggle(); }
        catch (Exception error) { Log.Write($"[{Mod}] Opening '{Title}' failed: {error}"); }
    }
}

public static class Hotkeys
{
    static readonly List<ModWindow> Registered = new();
    public static IReadOnlyList<ModWindow> Windows => Registered;

    internal static ModWindow Add(string mod, string title, Action toggle, Key defaultKey)
    {
        var window = new ModWindow(mod, title, toggle, defaultKey);
        Registered.Add(window);
        return window;
    }

    internal static void OnFrame()
    {
        for (int index = 0; index < Registered.Count; index++)
        {
            ModWindow window = Registered[index];
            bool down = window.DefaultKey != Key.None && Input.IsKeyPressed(window.DefaultKey);
            bool pressed = down && !window.WasDown;
            window.WasDown = down;
            if (pressed) window.Press();
        }
    }
}
