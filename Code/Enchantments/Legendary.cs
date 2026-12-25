using System.Collections.Generic;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using WarframeMod.Code.Extensions;

namespace WarframeMod.Code.Enchantments;

public sealed class Legendary : WarframeModEnchantment
{
    protected override string? CustomIconPath => "legendary.png".EnchantmentUiPath();

	public override bool ShowAmount => false;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new IntVar("Increment", 1)];

    public override bool CanEnchant(CardModel card)
    {
        if (!base.CanEnchant(card))
        {
            return false;
        }
        return card.IsUpgradable;
    }
}