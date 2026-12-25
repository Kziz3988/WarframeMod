using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.Random;
using WarframeMod.Code.Powers.Debuff;

namespace WarframeMod.Code.Powers;

public class ElementData
{
    public Dictionary<Type, decimal> Elements { get; set; }

    public decimal Amount => Elements.Values.Sum();

    public static readonly Dictionary<string, Type> LocStringKeys = new()
    {
        {"ColdPower", typeof(ColdPower)},
        {"ElectricityPower", typeof(ElectricityPower)},
        {"HeatPower", typeof(HeatPower)},
        {"PoisonPower", typeof(PoisonPower)},
    };

    public static readonly Dictionary<Type, IEnumerable<IHoverTip>> HoverTips = new()
    {
        {typeof(ColdPower), [HoverTipFactory.FromPower<ColdPower>(), StunIntent.GetStaticHoverTip()]},
        {typeof(ElectricityPower), [HoverTipFactory.FromPower<ElectricityPower>(), StunIntent.GetStaticHoverTip()]},
        {typeof(HeatPower), [HoverTipFactory.FromPower<HeatPower>(), HoverTipFactory.Static(StaticHoverTip.Block)]},
        {typeof(PoisonPower), [HoverTipFactory.FromPower<PoisonPower>()]},
    };

    public ElementData()
    {
        Elements = new Dictionary<Type, decimal>
        {
            {typeof(ColdPower), 0},
            {typeof(ElectricityPower), 0},
            {typeof(HeatPower), 0},
            {typeof(PoisonPower), 0}
        };
    }

    public static ElementData operator +(ElementData a, ElementData b)
    {
        ElementData result = new();
        foreach (Type name in result.Elements.Keys)
        {
            result.Elements[name] = a.Elements[name] + b.Elements[name];
        }
        return result;
    }

    public static ElementData operator *(int a, ElementData b)
    {
        ElementData result = new();
        foreach (Type name in result.Elements.Keys)
        {
            result.Elements[name] = a * b.Elements[name];
        }
        return result;
    }

    public static ElementData RandomElement(Rng rng)
    {
        ElementData element = new();
        Type key = rng.NextItem(HoverTips.Keys) ?? HoverTips.Keys.First();
        element.Elements[key] = 1;
        return element;
    }

    public async Task Apply(PlayerChoiceContext choiceContext, Creature target, Creature? applier, CardModel? cardSource, bool silent = false)
    {
        foreach (var kvp in Elements)
        {
            await WarframeModPower.Apply(kvp.Key, choiceContext, target, kvp.Value, applier, cardSource, silent);
        }
    }

    public static IHoverTip GetStaticHoverTip()
	{
		LocString description = new LocString("static_hover_tips", "WARFRAMEMOD-ELEMENT.description");
		return new HoverTip(new LocString("static_hover_tips", "WARFRAMEMOD-ELEMENT.title"), description);
	}
}
