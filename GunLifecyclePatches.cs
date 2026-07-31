using System;
using HarmonyLib;
using Pigeon.Movement;

[HarmonyPatch]
public static class GunLifecyclePatches
{
    [HarmonyPatch(typeof(Gun), "Setup", typeof(Player), typeof(PlayerAnimation), typeof(IGear))]
    [HarmonyPostfix]
    private static void SetupPostfix(Gun __instance)
    {
        try
        {
            AimConstraints.ApplyLockSprinting(__instance);
            AimConstraints.ApplySlidingOverrideToLocalPlayer();
        }
        catch (Exception ex)
        {
            AimAnyTimePlugin.Logger.LogError($"Error in Gun.Setup patch: {ex.Message}");
        }
    }

    [HarmonyPatch(typeof(Gun), "Enable")]
    [HarmonyPrefix]
    private static void EnablePrefix(Gun __instance)
    {
        try
        {
            AimConstraints.ApplyLockSprinting(__instance);
            AimConstraints.ApplySlidingOverrideToLocalPlayer();
        }
        catch (Exception ex)
        {
            AimAnyTimePlugin.Logger.LogError($"Error in Gun.Enable prefix: {ex.Message}");
        }
    }
}