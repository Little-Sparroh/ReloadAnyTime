using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

[HarmonyPatch]
public static class CanAimPatches
{
    private static readonly FieldInfo isAimInputHeldField = AccessTools.Field(typeof(Gun), "isAimInputHeld");
    private static readonly FieldInfo lastPressedAimTimeField = AccessTools.Field(typeof(Gun), "lastPressedAimTime");
    private static readonly FieldInfo lastPressedFireTimeField = AccessTools.Field(typeof(Gun), "lastPressedFireTime");
    private static readonly FieldInfo gunDataField = AccessTools.Field(typeof(Gun), "gunData");

    [HarmonyPatch(typeof(Gun), "CanAim")]
    [HarmonyPrefix]
    private static bool CanAimPrefix(Gun __instance, ref bool __result)
    {
        try
        {
            var player = __instance.Player;
            if (player == null || isAimInputHeldField == null || gunDataField == null)
                return true;

            var isAimInputHeld = (bool)isAimInputHeldField.GetValue(__instance);
            var gunData = (GunData)gunDataField.GetValue(__instance);
            var constraints = gunData.fireConstraints;

            var slideMode =
                player.OverrideCanAimWhileSliding > constraints.canAimWhileSliding
                    ? player.OverrideCanAimWhileSliding
                    : constraints.canAimWhileSliding;

            if (ConfigManager.EnableCanAimWhileSliding.Value)
                slideMode = FireConstraints.ActionFireMode.CanPerformDuring;

            var canAimWhileSliding =
                slideMode > FireConstraints.ActionFireMode.CannotPerformDuring || !player.Sliding;

            var canAimWhileReloading =
                !__instance.Reloading
                || constraints.canAimWhileReloading
                || ConfigManager.EnableCanAimWhileReloading.Value;

            var flag = isAimInputHeld
                       && canAimWhileSliding
                       && canAimWhileReloading
                       && !player.IsFireLocked;

            if (flag)
            {
                if (player.IsSprinting)
                {
                    if (ConfigManager.EnableCanAimWhileSprinting.Value)
                    {
                    }
                    else
                    {
                        var lastPressedAimTime = lastPressedAimTimeField != null
                            ? (float)lastPressedAimTimeField.GetValue(__instance)
                            : 0f;

                        if (player.StartSprintTime >= lastPressedAimTime)
                            flag = false;
                        else
                            player.StopSprint();
                    }
                }
            }
            else if (__instance.IsAiming
                     && !__instance.WantsToFire
                     && !ConfigManager.EnableCanAimWhileSprinting.Value)
            {
                var lastPressedFireTime = lastPressedFireTimeField != null
                    ? (float)lastPressedFireTimeField.GetValue(__instance)
                    : 0f;

                if (Time.time - Mathf.Max(__instance.LastFireTime, lastPressedFireTime) > 0.5f)
                    player.ResumeSprint();
            }

            __result = flag;
            return false;
        }
        catch (Exception ex)
        {
            AimAnyTimePlugin.Logger.LogError($"Error in CanAim patch: {ex.Message}");
            return true;
        }
    }
}