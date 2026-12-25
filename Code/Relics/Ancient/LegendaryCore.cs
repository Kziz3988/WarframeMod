using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using WarframeMod.Code.Enchantments;

namespace WarframeMod.Code.Relics.Ancient;

public sealed class LegendaryCore : WarframeModRelic
{
	public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => HoverTipFactory.FromEnchantment<Legendary>();

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(2)];

    public override async Task AfterObtained()
	{
        List<CardModel> cards = (await CardSelectCmd.FromDeckForEnchantment(base.Owner, ModelDb.Enchantment<Legendary>(), 1, ModelDb.Enchantment<Legendary>().CanEnchant, new CardSelectorPrefs(CardSelectorPrefs.EnchantSelectionPrompt, base.DynamicVars.Cards.IntValue))).ToList();
        foreach (CardModel card in cards)
        {
            CardCmd.Enchant<Legendary>(card, 1m);
        }
	}
}
