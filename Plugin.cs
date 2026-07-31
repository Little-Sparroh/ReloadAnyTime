using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

[BepInPlugin(PluginGUID, PluginName, PluginVersion)]
[MycoMod(null)]
public class AimAnyTimePlugin : BaseUnityPlugin
{
    public const string PluginGUID = "sparroh.aimanytime";
    public const string PluginName = "AimAnyTime";
    public const string PluginVersion = "1.1.1";

    internal new static ManualLogSource Logger;

    private Harmony harmony;

    private void Awake()
    {
        Logger = base.Logger;

        ConfigManager.Initialize(Config, Logger);

        harmony = new Harmony(PluginGUID);

        try
        {
            harmony.PatchAll(typeof(CanAimPatches));
            harmony.PatchAll(typeof(ReloadAimAnimationPatches));
            harmony.PatchAll(typeof(GunLifecyclePatches));
            Logger.LogInfo("Harmony patches applied.");
        }
        catch (Exception ex)
        {
            Logger.LogError($"Error applying patches: {ex.Message}");
        }

        Logger.LogInfo($"{PluginName} v{PluginVersion} loaded successfully.");
    }

    private void Update()
    {
        ConfigManager.Tick();

        if (ConfigManager.ConsumePendingRefresh())
            AimConstraints.RefreshAll();
    }

    private void OnDestroy()
    {
        ConfigManager.Dispose();
        harmony?.UnpatchSelf();
    }
}