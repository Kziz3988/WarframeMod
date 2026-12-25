using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace WarframeMod.Code.Extensions;

public static class AttackCommandExtensions
{
    public static decimal GetBaseDamagePerHit(this AttackCommand instance)
    {
        var field = typeof(AttackCommand)
            .GetField(
                "_damagePerHit",
                BindingFlags.NonPublic | BindingFlags.Instance);

        if (field == null)
        {
            throw new InvalidOperationException("Cannot find _damagePerHit field");
        }

        return (decimal)field.GetValue(instance)!;
    }

    public static int GetBaseHitCount(this AttackCommand instance)
    {
        var field = typeof(AttackCommand)
            .GetField(
                "_hitCount",
                BindingFlags.NonPublic | BindingFlags.Instance);

        if (field == null)
        {
            throw new InvalidOperationException("Cannot find _hitCount field");
        }

        return (int)field.GetValue(instance)!;
    }

    public static CalculatedDamageVar? GetCalculatedDamageVar(this AttackCommand instance)
    {
        var field = typeof(AttackCommand)
            .GetField(
                "_calculatedDamageVar",
                BindingFlags.NonPublic | BindingFlags.Instance);

        if (field == null)
        {
            throw new InvalidOperationException("Cannot find _calculatedDamageVar field");
        }

        return (CalculatedDamageVar?)field.GetValue(instance);
    }

    public static AttackCommand Targeting(this AttackCommand instance, IEnumerable<Creature> targets)
    {
        IReadOnlyList<Creature> targetList = targets?.ToList() ?? throw new ArgumentNullException(nameof(targets));
        if (targetList.Count == 0)
        {
            throw new ArgumentException("At least one target is required.", nameof(targets));
        }

        CombatSide targetSide = targetList[0].Side;
        if (targetSide == CombatSide.None || targetList.Any((Creature c) => c.Side != targetSide))
        {
            throw new ArgumentException("All targets must be alive creatures on the same side.", nameof(targets));
        }

        FieldInfo? singleTargetField = typeof(AttackCommand)
            .GetField("_singleTarget", BindingFlags.NonPublic | BindingFlags.Instance)
            ?? typeof(AttackCommand)
            .GetField("<SingleTarget>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);
        PropertyInfo? singleTargetProperty = typeof(AttackCommand)
            .GetProperty("SingleTarget", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        if (singleTargetField == null && singleTargetProperty == null)
        {
            throw new InvalidOperationException("Cannot find _singleTarget field / SingleTarget property");
        }
        if ((singleTargetField?.GetValue(instance) ?? singleTargetProperty?.GetValue(instance)) != null)
        {
            throw new InvalidOperationException("Targets already set.");
        }

        var combatStateField = typeof(AttackCommand)
            .GetField("_combatState", BindingFlags.NonPublic | BindingFlags.Instance);
        if (combatStateField == null)
        {
            throw new InvalidOperationException("Cannot find _combatState field");
        }
        if (combatStateField.GetValue(instance) != null)
        {
            throw new InvalidOperationException("Already set to target opponents of attacker");
        }

        Creature? attacker = instance.Attacker;
        ICombatState? realCombatState = attacker?.CombatState;
        if (attacker == null || realCombatState == null)
        {
            throw new InvalidOperationException("We require an attacker with a combat state to be able to grab its opponents");
        }

        var proxy = DispatchProxy.Create<ICombatState, TargetListCombatStateProxy>();
        ((TargetListCombatStateProxy)(object)proxy).Initialize(realCombatState, targetList);
        combatStateField.SetValue(instance, proxy);

        var targetSideField = typeof(AttackCommand)
            .GetField("<TargetSide>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);
        if (targetSideField == null)
        {
            throw new InvalidOperationException("Cannot find <TargetSide>k__BackingField field");
        }
        targetSideField.SetValue(instance, targetSide);

        return instance;
    }
}

public class TargetListCombatStateProxy : DispatchProxy
{
    private ICombatState _inner = null!;
    private IReadOnlyList<Creature> _targets = Array.Empty<Creature>();

    public void Initialize(ICombatState inner, IReadOnlyList<Creature> targets)
    {
        _inner = inner;
        _targets = targets;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod == null)
        {
            return _inner.ToString();
        }

        if (targetMethod.Name == nameof(ICombatState.GetOpponentsOf))
        {
            return _targets;
        }

        return targetMethod.Invoke(_inner, args);
    }
}