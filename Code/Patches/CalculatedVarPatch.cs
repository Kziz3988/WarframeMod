using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using WarframeMod.Code.DynamicVars;
using WarframeMod.Code.Extensions;

namespace WarframeMod.Code.Patches;

[HarmonyPatch(typeof(CalculatedVar))]
public static class CalculatedVarPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(CalculatedVar.Calculate), [typeof(Creature)])]
    private static void CalculatePostfixPatch(CalculatedVar __instance, Creature? target, ref decimal __result)
    {
        if (__instance is CalculatedDamageVar || !__instance.TryGetFinalMultiplier(out _))
        {
            return;
        }
        __result = Math.Max(0m, __result * __instance.EvaluateFinalMultiplier(__instance.GetOwnerCard(), target));
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(CalculatedVar.Calculate), [typeof(Creature)])]
    private static bool CalculatePrefixPatch(CalculatedVar __instance, Creature? target, ref decimal __result)
    {
        if (__instance is not PerTargetCalculatedDamageVar perTargetVar)
        {
            return true;
        }
        if (perTargetVar.GetOwnerCard() == null)
        {
            return true;
        }
        __result = perTargetVar.Calculate(target, PerTargetCalculatedDamageVar.ResolveAllTargets(perTargetVar.GetOwnerCard()));
        return false;
    }
}
