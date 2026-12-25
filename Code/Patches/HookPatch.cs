using System;
using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using WarframeMod.Code.DynamicVars;
using WarframeMod.Code.Extensions;

namespace WarframeMod.Code.Patches;

[HarmonyPatch(typeof(Hook))]
public static class HookPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(Hook.ModifyDamage))]
    private static void ModifyDamagePatch(Creature? target, CardModel? cardSource, ref decimal __result)
    {
        if (cardSource == null)
        {
            return;
        }
        foreach (DynamicVar dynVar in cardSource.DynamicVars.Values)
        {
            if (dynVar is not CalculatedDamageVar calcVar)
            {
                continue;
            }
            if (calcVar is PerTargetCalculatedDamageVar perTargetVar
                && perTargetVar.TryGetPerTargetFinalMultiplier(out _))
            {
                IReadOnlyList<Creature>? allTargets = PerTargetCalculatedDamageVar.CurrentAttackTargets;
                __result = Math.Max(0m, __result * perTargetVar.EvaluateFinalMultiplier(cardSource, target, allTargets));
                continue;
            }
            if (calcVar.TryGetFinalMultiplier(out _))
            {
                __result = Math.Max(0m, __result * calcVar.EvaluateFinalMultiplier(cardSource, target));
            }
        }
    }
}
