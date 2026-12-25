using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Models.Relics;
using WarframeMod.Code.Character;
using WarframeMod.Code.Extensions;
using WarframeMod.Code.Relics.Ancient;

namespace WarframeMod.Code.Patches;

[HarmonyPatch(nameof(Neow))]
public static class NeowPatch
{
    [HarmonyPostfix]
    [HarmonyPatch(typeof(Neow), "CurseOptions", MethodType.Getter)]
    static void GetCurseOptionsPatch(Neow __instance, ref IEnumerable<EventOption> __result)
    {
        var modifiedOptions = __result;
        modifiedOptions = AddRelicOption<OrokinCipher>(__instance, modifiedOptions);
        modifiedOptions = AddRelicOption<Plastids>(__instance, modifiedOptions);
        modifiedOptions = AddRelicOption<RivenSliver>(__instance, modifiedOptions);
        __result = modifiedOptions;
        if (__instance.Owner == null || !__instance.Owner.Character.IsWarframe())
        {
            return;
        }
        modifiedOptions = ReplaceRelicOption<LeafyPoultice, NewLeafyPoultice>(__instance, modifiedOptions);
        NewLeafyPoultice? newLeafyPoultice = (NewLeafyPoultice?)modifiedOptions.First(r => r.Relic?.GetType() == typeof(NewLeafyPoultice)).Relic;
        if (newLeafyPoultice != null)
        {
            newLeafyPoultice.Strike = WarframeModCardPool.CustomStrikeAndDefend[__instance.Owner.Character.Id].strike;
            newLeafyPoultice.Defend = WarframeModCardPool.CustomStrikeAndDefend[__instance.Owner.Character.Id].defend;
        }
        __result = modifiedOptions;
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Neow), "NeowsTalismanOption", MethodType.Getter)]
    static bool GetNeowsTalismanOptionPatch(Neow __instance, ref EventOption __result)
    {
        if (__instance.Owner == null || !__instance.Owner.Character.IsWarframe())
        {
            return true;
        }
        var modifiedOption = __instance.RelicOption<NewNeowsTalisman>();
        NewNeowsTalisman? newNeowsTalisman = (NewNeowsTalisman?)modifiedOption.Relic;
        if (newNeowsTalisman != null)
        {
            newNeowsTalisman.Strike = WarframeModCardPool.CustomStrikeAndDefend[__instance.Owner.Character.Id].strike;
            newNeowsTalisman.Defend = WarframeModCardPool.CustomStrikeAndDefend[__instance.Owner.Character.Id].defend;
        }
        __result = modifiedOption;
        return false;
    }

    [HarmonyPostfix]
    [HarmonyPatch(typeof(Neow), "PositiveOptions", MethodType.Getter)]
    static void GetPositiveOptionsPatch(Neow __instance, ref IEnumerable<EventOption> __result)
    {
        var modifiedOptions = __result;
        if (__instance.Owner == null)
        {
            modifiedOptions = AddRelicOption<Endo>(__instance, modifiedOptions);
            modifiedOptions = AddRelicOption<LegendaryCore>(__instance, modifiedOptions);
        }
        else if (__instance.Owner.PlayerRng.Rewards.NextBool())
        {
            modifiedOptions = AddRelicOption<Endo>(__instance, modifiedOptions);
        }
        else
        {
            modifiedOptions = AddRelicOption<LegendaryCore>(__instance, modifiedOptions);
        }
        modifiedOptions = AddRelicOption<RequiemUltimatum>(__instance, modifiedOptions);
        modifiedOptions = AddRelicOption<TemporalDust>(__instance, modifiedOptions);
        modifiedOptions = AddRelicOption<VoidTraces>(__instance, modifiedOptions);
        Vosfor vosfor = (Vosfor)ModelDb.Relic<Vosfor>().ToMutable();
        if (__instance.Owner != null)
        {
            vosfor.SetupForPlayer(__instance.Owner);
        }
        modifiedOptions = AddRelicOption(__instance, vosfor, modifiedOptions);
        __result = modifiedOptions;
    }

    static IEnumerable<EventOption> AddRelicOption<T>(Neow __instance, IEnumerable<EventOption> originalOptions)
        where T : RelicModel, new()
    {
        List<EventOption> result = originalOptions.ToList();
        var newOption = __instance.RelicOption<T>();
        result.Add(newOption);
        return result;
    }

    static IEnumerable<EventOption> AddRelicOption(Neow __instance, RelicModel relic, IEnumerable<EventOption> originalOptions)
    {
        List<EventOption> result = originalOptions.ToList();
        var newOption = __instance.RelicOption(relic);
        result.Add(newOption);
        return result;
    }

    static IEnumerable<EventOption> ReplaceRelicOption<TOriginal, TReplacement>(Neow __instance, IEnumerable<EventOption> originalOptions)
        where TOriginal : RelicModel, new()
        where TReplacement : RelicModel, new()
    {
        var result = new List<EventOption>();

        foreach (var option in originalOptions)
        {
            if (option.Relic is TOriginal)
            {
                var newOption = __instance.RelicOption<TReplacement>("INITIAL");
                result.Add(newOption);
            }
            else
            {
                result.Add(option);
            }
        }

        return result;
    }
}