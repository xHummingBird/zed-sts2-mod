using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace Zed.ZedCode.Extensions;

public static class ZedAssets
{
    private static PackedScene? _zedScene;
    private static PackedScene? _vfxScene;

    private const string ZedScenePath = "res://Zed/scenes/zed.tscn";
    private const string VfxPath = "res://Zed/scenes/vfx.tscn";
    
    
    public static bool IsZedInRun(IRunState runState)
    {
        return runState?.Players?.Any(
            p => p?.Character is Zed.ZedCode.Character.Zed
        ) ?? false;
    }

    public static PackedScene? ZedScene
    {
        get
        {
            _zedScene = LoadOrReload(_zedScene, ZedScenePath, "Zed scene");
            return _zedScene;
        }
    }

    public static PackedScene? VfxScene
    {
        get
        {
            _vfxScene = LoadOrReload(_vfxScene, VfxPath, "VFX");
            return _vfxScene;
        }
    }
    
    private static PackedScene? LoadOrReload(PackedScene? cachedScene, string path, string label)
    {
        if (cachedScene != null && GodotObject.IsInstanceValid(cachedScene))
            return cachedScene;

        GD.Print($"ZedAssets: Loading {label} from {path}");

        var scene = GD.Load<PackedScene>(path);

        if (scene == null)
        {
            GD.PrintErr($"ZedAssets: FAILED to load {label}: {path}");
            return null;
        }

        GD.Print($"ZedAssets: Loaded {label}");
        return scene;
    }

    public static void EnsurePreloaded()
    {
        _ = ZedScene;
        _ = VfxScene;

        GD.Print("ZedAssets: EnsurePreloaded finished");
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterActEntered))]
public static class ZedAfterActEnteredPreloadPatch
{
    [HarmonyPrefix]
    public static void Prefix(IRunState runState)
    {
        // var player = runState?.Players?.FirstOrDefault();
        //
        // if (player?.Character is not Character.Zed)
        //     return;
        if (!ZedAssets.IsZedInRun(runState))
            return;
        
        GD.Print("AfterActEntered: Zed detected → preloading");

        ZedAssets.EnsurePreloaded();
    }
}


[HarmonyPatch(typeof(Hook), nameof(Hook.AfterRoomEntered))]
public static class ZedAfterRoomEnteredPreloadPatch
{
    [HarmonyPrefix]
    public static void Prefix(IRunState runState, AbstractRoom room)
    {
        // var player = runState?.Players?.FirstOrDefault();
        //
        // if (player?.Character is not Character.Zed)
        //     return;
        if (!ZedAssets.IsZedInRun(runState))
            return;
        
        GD.Print($"AfterRoomEntered: Zed detected → preloading. Room = {room.GetType().Name}");

        ZedAssets.EnsurePreloaded();
    }
}
