using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using WarframeMod.Code.Extensions;
using WarframeMod.Code.Powers.Debuff;

namespace WarframeMod.Code.Powers;

public class SecondaryElementData
{
    public Type Type { get; }

    public int Amount { get; }

    public SecondaryElementData(PowerModel element1, PowerModel element2)
    {
        Type elem1 = element1.GetType();
        Type elem2 = element2.GetType();
        if (!element1.IsElement())
        {
            throw new ArgumentException($"Element 1 is not an Element type: {element1}");
        }
        if (!element2.IsElement())
        {
            throw new ArgumentException($"Element 2 is not an Element type: {element2}");
        }
        if (elem1 == elem2)
        {
            throw new ArgumentException($"Combining two identical Elements is invalid: {element1}");
        }
        Amount = Math.Min(element1.Amount, element2.Amount);
        HashSet<Type> elems = [elem1, elem2];
        foreach (var (key, value) in Combination)
        {
            if (key.SetEquals(elems))
            {
                Type = value;
                return;
            }
        }
        throw new InvalidOperationException($"Cannot find a valid Secondary Element for combination: {elem1}, {elem2}");
    }
    
    public static readonly List<(HashSet<Type> key, Type value)> Combination = [
        ([typeof(ColdPower), typeof(HeatPower)], typeof(BlastPower)),
        ([typeof(ElectricityPower), typeof(PoisonPower)], typeof(CorrosivePower)),
        ([typeof(HeatPower), typeof(PoisonPower)], typeof(GasPower)),
        ([typeof(ColdPower), typeof(ElectricityPower)], typeof(MagneticPower)),
        ([typeof(ElectricityPower), typeof(HeatPower)], typeof(RadiationPower)),
        ([typeof(ColdPower), typeof(PoisonPower)], typeof(ViralPower)),
    ];

    public async Task Apply(PlayerChoiceContext choiceContext, Creature target, Creature? applier, CardModel? cardSource, bool silent = false)
    {
        await WarframeModPower.Apply(Type, choiceContext, target, Amount, applier, cardSource, silent);
    }
    
    public static IEnumerable<IHoverTip> GetStaticHoverTips()
	{
		LocString description1 = new LocString("static_hover_tips", "WARFRAMEMOD-SECONDARY_ELEMENT.description");
        LocString description2 = new LocString("static_hover_tips", "WARFRAMEMOD-COMBINATION_RULE.description");
		return
        [
            new HoverTip(new LocString("static_hover_tips", "WARFRAMEMOD-SECONDARY_ELEMENT.title"), description1),
            new HoverTip(new LocString("static_hover_tips", "WARFRAMEMOD-COMBINATION_RULE.title"), description2)
        ];
	}
}