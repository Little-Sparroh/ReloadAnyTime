using System;
using System.IO;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using UnityEngine;

public static class ConfigManager
{
    private const float DebounceSeconds = 0.25f;

    private static ConfigFile config;
    private static ManualLogSource logger;
    private static FileSystemWatcher configWatcher;
    private static volatile bool pendingConstraintRefresh;
    private static volatile bool reloadPending;
    private static float lastReloadTime;
    public static ConfigEntry<bool> EnableCanAimWhileSliding { get; private set; }
    public static ConfigEntry<bool> EnableCanAimWhileReloading { get; private set; }
    public static ConfigEntry<bool> EnableCanAimWhileSprinting { get; private set; }
    public static ConfigEntry<bool> ShowReloadAnimWhileAiming { get; private set; }

    public static void Initialize(ConfigFile configFile, ManualLogSource log)
    {
        config = configFile;
        logger = log;

        EnableCanAimWhileSliding = config.Bind(
            "General",
            "Can Aim While Sliding",
            true,
            "Allows aiming weapons while sliding.");

        EnableCanAimWhileReloading = config.Bind(
            "General",
            "Can Aim While Reloading",
            true,
            "Keeps ADS active while reloading (FOV/aim state). Pair with Show Reload Anim While Aiming for visible reload feedback.");

        EnableCanAimWhileSprinting = config.Bind(
            "General",
            "Can Aim While Sprinting",
            true,
            "Allows aiming weapons while sprinting without cancelling sprint.");

        ShowReloadAnimWhileAiming = config.Bind(
            "General",
            "Show Reload Anim While Aiming",
            true,
            "While ADS-reloading, temporarily hide the aim pose so the reload animation is visible. ADS state (FOV) stays active.");

        EnableCanAimWhileSliding.SettingChanged += OnSettingChanged;
        EnableCanAimWhileReloading.SettingChanged += OnSettingChanged;
        EnableCanAimWhileSprinting.SettingChanged += OnSettingChanged;
        ShowReloadAnimWhileAiming.SettingChanged += OnSettingChanged;

        try
        {
            SetupFileWatcher();
        }
        catch (Exception ex)
        {
            logger.LogError($"Error setting up config file watcher: {ex.Message}");
        }
    }


    public static void Tick()
    {
        if (!reloadPending)
            return;

        if (Time.unscaledTime - lastReloadTime < DebounceSeconds)
            return;

        reloadPending = false;
        lastReloadTime = Time.unscaledTime;

        try
        {
            config.Reload();
            pendingConstraintRefresh = true;
            logger.LogInfo("Config reloaded from disk.");
        }
        catch (Exception ex)
        {
            logger.LogError($"Error reloading config: {ex.Message}");
        }
    }

    public static bool ConsumePendingRefresh()
    {
        if (!pendingConstraintRefresh)
            return false;

        pendingConstraintRefresh = false;
        return true;
    }

    public static void Dispose()
    {
        if (EnableCanAimWhileSliding != null)
            EnableCanAimWhileSliding.SettingChanged -= OnSettingChanged;
        if (EnableCanAimWhileReloading != null)
            EnableCanAimWhileReloading.SettingChanged -= OnSettingChanged;
        if (EnableCanAimWhileSprinting != null)
            EnableCanAimWhileSprinting.SettingChanged -= OnSettingChanged;
        if (ShowReloadAnimWhileAiming != null)
            ShowReloadAnimWhileAiming.SettingChanged -= OnSettingChanged;

        if (configWatcher != null)
        {
            configWatcher.EnableRaisingEvents = false;
            configWatcher.Changed -= OnConfigFileChanged;
            configWatcher.Created -= OnConfigFileChanged;
            configWatcher.Renamed -= OnConfigFileChanged;
            configWatcher.Dispose();
            configWatcher = null;
        }
    }

    private static void SetupFileWatcher()
    {
        configWatcher = new FileSystemWatcher(Paths.ConfigPath, $"{AimAnyTimePlugin.PluginGUID}.cfg");
        configWatcher.NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.FileName;
        configWatcher.Changed += OnConfigFileChanged;
        configWatcher.Created += OnConfigFileChanged;
        configWatcher.Renamed += OnConfigFileChanged;
        configWatcher.EnableRaisingEvents = true;
    }

    private static void OnConfigFileChanged(object sender, FileSystemEventArgs e)
    {
        reloadPending = true;
    }

    private static void OnSettingChanged(object sender, EventArgs e)
    {
        pendingConstraintRefresh = true;
    }
}