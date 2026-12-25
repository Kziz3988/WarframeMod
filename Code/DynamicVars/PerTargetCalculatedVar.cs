using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace WarframeMod.Code.DynamicVars;

/// <summary>
/// A CalculatedDamageVar whose multipliers can be evaluated separately for every target of an AOE attack.
/// The delegates receive the current target and the full list of targets pulled from CombatState.
/// Requires <see cref="WarframeMod.Code.Patches.CreatureCmdPatch"/> and
/// <see cref="WarframeMod.Code.Patches.PerTargetCalculatedDamageVarPatch"/> to be loaded.
/// </summary>
public sealed class PerTargetCalculatedDamageVar : CalculatedDamageVar
{
    [ThreadStatic]
    internal static IReadOnlyList<Creature>? CurrentAttackTargets;

    private Func<CardModel, Creature?, IReadOnlyList<Creature>, decimal>? _perTargetCalc;
    private Func<CardModel, Creature?, IReadOnlyList<Creature>, decimal>? _perTargetFinalMultiplier;

    public PerTargetCalculatedDamageVar(ValueProp props) : base(props)
    {
        WithMultiplier((CardModel _, Creature? _) => 1m);
    }

    public PerTargetCalculatedDamageVar WithPerTargetMultiplier(
        Func<CardModel, Creature?, IReadOnlyList<Creature>, decimal> multiplierCalc)
    {
        if (_perTargetCalc != null)
        {
            throw new InvalidOperationException($"Tried to set per-target multiplier calc on {this} twice!");
        }
        if (multiplierCalc.Target is AbstractModel)
        {
            throw new InvalidOperationException("Multiplier calc must be static!");
        }
        _perTargetCalc = multiplierCalc;
        return this;
    }

    public PerTargetCalculatedDamageVar WithPerTargetFinalMultiplier(
        Func<CardModel, Creature?, IReadOnlyList<Creature>, decimal> finalMultiplier)
    {
        if (_perTargetFinalMultiplier != null)
        {
            throw new InvalidOperationException($"Tried to set per-target final multiplier calc on {this} twice!");
        }
        if (finalMultiplier.Target is AbstractModel)
        {
            throw new InvalidOperationException("Final multiplier calc must be static!");
        }
        _perTargetFinalMultiplier = finalMultiplier;
        return this;
    }

    public PerTargetCalculatedDamageVar WithFinalMultiplier(
        Func<CardModel, Creature?, decimal> finalMultiplier)
    {
        return WithPerTargetFinalMultiplier((card, target, _) => finalMultiplier(card, target));
    }

    public bool TryGetPerTargetFinalMultiplier(
        out Func<CardModel, Creature?, IReadOnlyList<Creature>, decimal>? finalMultiplier)
    {
        finalMultiplier = _perTargetFinalMultiplier;
        return finalMultiplier != null;
    }

    public decimal EvaluateFinalMultiplier(CardModel? card, Creature? target, IReadOnlyList<Creature>? allTargets)
    {
        if (card == null || !CombatManager.Instance.IsInProgress || card.CombatState == null || _perTargetFinalMultiplier == null)
        {
            return 1m;
        }
        return _perTargetFinalMultiplier(card, target, allTargets ?? ResolveAllTargets(card));
    }

    public static IReadOnlyList<Creature> ResolveAllTargets(CardModel? card)
    {
        ICombatState? combatState = card?.CombatState;
        if (combatState == null || !CombatManager.Instance.IsInProgress)
        {
            return Array.Empty<Creature>();
        }
        Creature? ownerCreature = card!.Owner?.Creature;
        if (ownerCreature != null && ownerCreature.CombatState == combatState)
        {
            return combatState.GetOpponentsOf(ownerCreature);
        }
        return combatState.HittableEnemies;
    }

    /// <summary>
    /// Called by <see cref="WarframeMod.Code.Patches.CreatureCmdPatch"/> once per damage target.
    /// Mirrors CalculatedVar.Calculate(Creature?), with allTargets exposed as an extra argument.
    /// </summary>
    public decimal Calculate(Creature? target, IReadOnlyList<Creature> allTargets)
    {
        if (_perTargetCalc == null)
        {
            throw new InvalidOperationException("Per-target multiplier calc must be specified!");
        }
        CardModel cardModel = (CardModel)_owner!;
        decimal multiplier = CombatManager.Instance.IsInProgress && cardModel.CombatState != null ? _perTargetCalc(cardModel, target, allTargets) : 1m;
        return GetBaseVar().BaseValue + GetExtraVar().BaseValue * multiplier;
    }
}
