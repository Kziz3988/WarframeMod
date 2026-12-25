using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using WarframeMod.Code.Events;

namespace WarframeMod.Code.Relics.Ancient;

public sealed class OrokinCipher : WarframeModRelic
{
	public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new MaxHpVar(15),
        new CardsVar(1)
    ];

    public override async Task AfterObtained()
	{
        await CreatureCmd.LoseMaxHp(new ThrowingPlayerChoiceContext(), base.Owner.Creature, base.DynamicVars.MaxHp.BaseValue, null);
        var pool = OrokinVault.AttackEnchantments.Concat(OrokinVault.SkillEnchantments);
        EnchantmentModel? enchantment = base.Owner.PlayerRng.Rewards.NextItem(pool);
        if (enchantment == null)
        {
            return;
        }
        CardCreationOptions options = new CardCreationOptions([base.Owner.Character.CardPool], CardCreationSource.Other, CardRarityOddsType.Uniform, c => enchantment.CanEnchant(c)).WithFlags(CardCreationFlags.NoUpgradeRoll);
        List<CardModel> list = (from r in CardFactory.CreateForReward(base.Owner, base.DynamicVars.Cards.IntValue, options)
			select r.Card).ToList();
		if (list.Count > 0)
		{
			CardModel card = list[0];
            CardCmd.Enchant(enchantment.ToMutable(), card, 1m);
			CardCmd.PreviewCardPileAdd(await CardPileCmd.Add(card, PileType.Deck));
		}
	}
}
