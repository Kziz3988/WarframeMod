using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace WarframeMod.Code.Extensions;

public static class CalculatedVarExtensions
{
    private static readonly ConditionalWeakTable<CalculatedVar, Func<CardModel, Creature?, decimal>> FinalMultipliers = new();

    private static readonly FieldInfo? OwnerField = typeof(DynamicVar).GetField("_owner", BindingFlags.NonPublic | BindingFlags.Instance);

    /// <summary>
    /// Multiplies the final calculated value by an extra multiplier, after existing WithMultiplier
    /// and after additive damage modifiers such as Strength have been applied.
    /// </summary>
    public static T WithFinalMultiplier<T>(this T instance, Func<CardModel, Creature?, decimal> finalMultiplier)
        where T : CalculatedVar
    {
        if (FinalMultipliers.TryGetValue(instance, out _))
        {
            throw new InvalidOperationException($"Tried to set final multiplier calc on {instance} twice!");
        }
        if (finalMultiplier.Target is AbstractModel)
        {
            throw new InvalidOperationException("Final multiplier calc must be static!");
        }
        FinalMultipliers.Add(instance, finalMultiplier);
        return instance;
    }

    public static bool TryGetFinalMultiplier(this CalculatedVar instance, out Func<CardModel, Creature?, decimal>? finalMultiplier)
    {
        return FinalMultipliers.TryGetValue(instance, out finalMultiplier);
    }

    public static decimal EvaluateFinalMultiplier(this CalculatedVar instance, CardModel? card, Creature? target)
    {
        if (card == null || !CombatManager.Instance.IsInProgress || card.CombatState == null)
        {
            return 1m;
        }
        return FinalMultipliers.TryGetValue(instance, out Func<CardModel, Creature?, decimal>? calc) ? calc(card, target) : 1m;
    }

    public static CardModel? GetOwnerCard(this CalculatedVar instance)
    {
        return OwnerField?.GetValue(instance) as CardModel;
    }
}
