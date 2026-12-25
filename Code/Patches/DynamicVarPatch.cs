using System;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using WarframeMod.Code.Extensions;

namespace WarframeMod.Code.Patches;

[HarmonyPatch(typeof(DynamicVar))]
public static class DynamicVarPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(DynamicVar.Clone))]
    private static void ClonePatch(DynamicVar __instance, DynamicVar __result)
    {
        if (__instance is CalculatedVar calcVar
            && calcVar.TryGetFinalMultiplier(out Func<CardModel, Creature?, decimal>? finalMultiplier))
        {
            ((CalculatedVar)__result).WithFinalMultiplier(finalMultiplier!);
        }
    }
}