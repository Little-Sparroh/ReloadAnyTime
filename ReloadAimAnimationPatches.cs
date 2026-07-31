using System;
using System.Reflection;
using HarmonyLib;

[HarmonyPatch]
public static class ReloadAimAnimationPatches
{
    private static readonly FieldInfo animatorField = AccessTools.Field(typeof(Gun), "animator");

    private static readonly FieldInfo aimTransitionDurationField =
        AccessTools.Field(typeof(Gun), "aimTransitionDuration");

    private static readonly PropertyInfo enableAimAnimationsProperty =
        AccessTools.Property(typeof(Gun), "EnableAimAnimations");

    private static bool ShouldShowReloadOverAim(Gun gun)
    {
        return ConfigManager.EnableCanAimWhileReloading != null
               && ConfigManager.EnableCanAimWhileReloading.Value
               && ConfigManager.ShowReloadAnimWhileAiming != null
               && ConfigManager.ShowReloadAnimWhileAiming.Value
               && gun != null
               && gun.Reloading
               && gun.IsAiming;
    }

    private static void HideAimLayerForReload(Gun gun, bool instant)
    {
        if (animatorField == null)
            return;

        var animator = animatorField.GetValue(gun) as PlayerAnimation;
        if (animator == null)
            return;

        var duration = 0f;
        if (!instant && aimTransitionDurationField != null)
            duration = (float)aimTransitionDurationField.GetValue(gun);

        animator.DisableAimLayer(duration);
    }

    [HarmonyPatch(typeof(Gun), "HandleAim")]
    [HarmonyPostfix]
    private static void HandleAimPostfix(Gun __instance)
    {
        try
        {
            if (!ShouldShowReloadOverAim(__instance))
                return;

            if (enableAimAnimationsProperty != null
                && enableAimAnimationsProperty.GetValue(__instance) is bool enabled
                && !enabled)
                return;

            HideAimLayerForReload(__instance, true);
        }
        catch (Exception ex)
        {
            AimAnyTimePlugin.Logger.LogError($"Error in HandleAim reload-anim patch: {ex.Message}");
        }
    }

    [HarmonyPatch(typeof(Gun), "StartReloadAnimation")]
    [HarmonyPostfix]
    private static void StartReloadAnimationPostfix(Gun __instance)
    {
        try
        {
            if (ConfigManager.EnableCanAimWhileReloading == null
                || !ConfigManager.EnableCanAimWhileReloading.Value
                || ConfigManager.ShowReloadAnimWhileAiming == null
                || !ConfigManager.ShowReloadAnimWhileAiming.Value)
                return;

            if (__instance == null || !__instance.IsAiming)
                return;

            HideAimLayerForReload(__instance, true);
        }
        catch (Exception ex)
        {
            AimAnyTimePlugin.Logger.LogError($"Error in StartReloadAnimation patch: {ex.Message}");
        }
    }
}