using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using WarframeMod.Code.DynamicVars;

namespace WarframeMod.Code.Patches;

[HarmonyPatch(typeof(CreatureCmd))]
public static class CreatureCmdPatch
{
    private static readonly Type[] DamageParameterTypes =
    [
        typeof(PlayerChoiceContext),
        typeof(IEnumerable<DamageTargetData>),
        typeof(decimal),
        typeof(ValueProp),
        typeof(Creature),
        typeof(CardModel),
        typeof(CardPlay),
        typeof(ModifyDamageHookType)
    ];

    private static readonly MethodInfo DamageMethod =
        typeof(CreatureCmd).GetMethod("Damage", DamageParameterTypes)
        ?? throw new InvalidOperationException("Cannot find CreatureCmd.Damage(IEnumerable<DamageTargetData>, ...)");

    [ThreadStatic]
    private static bool _dispatching;

    [HarmonyPrefix]
    [HarmonyPatch(nameof(CreatureCmd.Damage),
    [
        typeof(PlayerChoiceContext),
        typeof(IEnumerable<DamageTargetData>),
        typeof(decimal),
        typeof(ValueProp),
        typeof(Creature),
        typeof(CardModel),
        typeof(CardPlay),
        typeof(ModifyDamageHookType)
    ])]
    private static bool DamagePatch(
        PlayerChoiceContext choiceContext,
        IEnumerable<DamageTargetData>? targetData,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay,
        ModifyDamageHookType modifyDamageHookType,
        ref Task<IEnumerable<DamageResult>>? __result)
    {
        if (_dispatching || targetData == null || cardSource == null)
        {
            return true;
        }
        if (!cardSource.DynamicVars.TryGetValue("CalculatedDamage", out DynamicVar? dynVar)
            || dynVar is not CalculatedDamageVar calcVar)
        {
            return true;
        }
        bool usesPerTargetVar = calcVar is PerTargetCalculatedDamageVar;
        if (!usesPerTargetVar)
        {
            return true;
        }

        List<DamageTargetData> data = targetData.ToList();
        if (data.Count <= 1)
        {
            return true;
        }

        IReadOnlyList<Creature> allTargets = data.Select(d => d.target).ToList();
        __result = DispatchAsync(
            calcVar, usesPerTargetVar, data, allTargets,
            choiceContext, props, dealer, cardSource, cardPlay, modifyDamageHookType);
        return false;
    }

    private static async Task<IEnumerable<DamageResult>> DispatchAsync(
        CalculatedDamageVar calcVar,
        bool usesPerTargetVar,
        List<DamageTargetData> data,
        IReadOnlyList<Creature> allTargets,
        PlayerChoiceContext choiceContext,
        ValueProp props,
        Creature? dealer,
        CardModel cardSource,
        CardPlay? cardPlay,
        ModifyDamageHookType modifyDamageHookType)
    {
        List<DamageResult> results = new List<DamageResult>();
        foreach (DamageTargetData entry in data)
        {
            decimal perTargetAmount = usesPerTargetVar
                ? ((PerTargetCalculatedDamageVar)calcVar).Calculate(entry.target, allTargets)
                : calcVar.Calculate(entry.target);

            object?[] args = [choiceContext, new[] { entry }, perTargetAmount, props, dealer, cardSource, cardPlay, modifyDamageHookType];

            Task<IEnumerable<DamageResult>> task;
            _dispatching = true;
            PerTargetCalculatedDamageVar.CurrentAttackTargets = allTargets;
            try
            {
                task = (Task<IEnumerable<DamageResult>>)DamageMethod.Invoke(null, args)!;
            }
            finally
            {
                PerTargetCalculatedDamageVar.CurrentAttackTargets = null;
                _dispatching = false;
            }
            results.AddRange(await task);
        }
        return results;
    }
}
