using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using WarframeMod.Code.Powers;

namespace WarframeMod.Code.Extensions;

public static class CardModelExtensions
{
    public static ElementData GetElements(this CardModel card)
    {
        ElementData data = new();
        foreach (var kvp in ElementData.LocStringKeys)
        {
            if (card.DynamicVars.ContainsKey(kvp.Key))
            {
                data.Elements[kvp.Value] += card.DynamicVars[kvp.Key].IntValue;
            }
        }
        return data;
    }

    public static decimal GetDamage(this CardModel card)
    {
        decimal damage = 0m;
        if (card.DynamicVars.ContainsKey("CalculatedDamage"))
        {
            damage = card.DynamicVars.CalculatedDamage.Calculate(null);
        }
        else if (card.DynamicVars.ContainsKey("Damage"))
        {
            damage = card.DynamicVars.Damage.BaseValue;
        }
        else if (card.DynamicVars.ContainsKey("OstyDamage"))
        {
            damage = card.DynamicVars.OstyDamage.BaseValue;
        }
        damage = Hook.ModifyDamage(card.Owner.RunState, card.Owner.Creature.CombatState, null, card.Owner.Creature, damage, ValueProp.Move, card, null, ModifyDamageHookType.All, CardPreviewMode.None, out IEnumerable<AbstractModel> _);
        return damage;
    }
}