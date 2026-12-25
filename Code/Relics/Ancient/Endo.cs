using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using WarframeMod.Code.Cards;

namespace WarframeMod.Code.Relics.Ancient;

public sealed class Endo : WarframeModRelic
{
	public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool HasUponPickupEffect => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];

    public override async Task AfterObtained()
	{
        List<CardModel> validCards = base.Owner.Deck.Cards.Where(c => c.IsUpgradable && !c.IsUpgraded).ToList();
        CardModel card = validCards.StableShuffle(base.Owner.PlayerRng.Transformations).First();
        CardCmd.Upgrade(card);
        CardSelectorPrefs prefs = new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, base.DynamicVars.Cards.IntValue, base.DynamicVars.Cards.IntValue);
		List<CardTransformation> transformations = (await CardSelectCmd.FromDeckForTransformation(base.Owner, prefs, (CardModel c) => new CardTransformation(c, CreateCopyFromOriginal(card, forPreview: true)))).Select((CardModel original) => new CardTransformation(original, CreateCopyFromOriginal(card, forPreview: false))).ToList();
		await CardCmd.Transform(transformations, base.Owner.PlayerRng.Transformations);
	}

    private CardModel CreateCopyFromOriginal(CardModel original, bool forPreview)
	{
        CardModel canonical = WarframeModCard.GetCard(original.GetType());
        CardModel cardModel = forPreview ? canonical.ToMutable() : base.Owner.RunState.CreateCard(canonical, base.Owner);
		if (original.IsUpgraded && cardModel.IsUpgradable)
		{
			if (forPreview)
			{
				cardModel.UpgradeInternal();
			}
			else
			{
				CardCmd.Upgrade(cardModel);
			}
		}
		if (original.Enchantment != null)
		{
			EnchantmentModel enchantmentModel = (EnchantmentModel)original.Enchantment.MutableClone();
			if (enchantmentModel.CanEnchant(cardModel))
			{
				if (forPreview)
				{
					cardModel.EnchantInternal(enchantmentModel, enchantmentModel.Amount);
					enchantmentModel.ModifyCard();
				}
				else
				{
					CardCmd.Enchant(enchantmentModel, cardModel, enchantmentModel.Amount);
				}
			}
		}
		return cardModel;
	}
}
