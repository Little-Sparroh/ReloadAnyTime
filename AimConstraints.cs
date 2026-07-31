using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Pigeon.Movement;
using Object = UnityEngine.Object;

public static class AimConstraints
{
    private static readonly FieldInfo lockSprintingField = AccessTools.Field(typeof(Gun), "lockSprinting");
    private static readonly Dictionary<int, bool> originalLockSprinting = new();

    public static void RefreshAll()
    {
        ApplyLockSprintingToAllGuns();
        ApplySlidingOverrideToLocalPlayer();
    }

    public static void ApplySlidingOverrideToLocalPlayer()
    {
        try
        {
            var player = Player.LocalPlayer;
            if (player == null)
                return;

            player.OverrideCanAimWhileSliding = ConfigManager.EnableCanAimWhileSliding.Value
                ? FireConstraints.ActionFireMode.CanPerformDuring
                : FireConstraints.ActionFireMode.CannotPerformDuring;
        }
        catch (Exception ex)
        {
            AimAnyTimePlugin.Logger.LogError($"Error applying sliding aim override: {ex.Message}");
        }
    }

    public static void ApplyLockSprintingToAllGuns()
    {
        try
        {
            var guns = Object.FindObjectsOfType<Gun>();
            for (var i = 0; i < guns.Length; i++)
                if (guns[i] != null)
                    ApplyLockSprinting(guns[i]);
        }
        catch (Exception ex)
        {
            AimAnyTimePlugin.Logger.LogError($"Error re-applying lockSprinting: {ex.Message}");
        }
    }

    public static void ApplyLockSprinting(Gun gun)
    {
        if (gun == null || lockSprintingField == null)
            return;

        try
        {
            var key = gun.GetInstanceID();
            var current = (bool)lockSprintingField.GetValue(gun);

            if (!originalLockSprinting.TryGetValue(key, out var original))
            {
                original = current;
                originalLockSprinting[key] = original;
            }

            var desired = ConfigManager.EnableCanAimWhileSprinting.Value ? false : original;
            if (current == desired)
                return;

            lockSprintingField.SetValue(gun, desired);

            if (gun.Active)
            {
                var player = gun.Player;
                if (player != null)
                {
                    if (current && !desired)
                        player.SprintLocks = Math.Max(0, player.SprintLocks - 1);
                    else if (!current && desired)
                        player.SprintLocks++;
                }
            }
        }
        catch (Exception ex)
        {
            AimAnyTimePlugin.Logger.LogError($"Error applying lockSprinting: {ex.Message}");
        }
    }
}