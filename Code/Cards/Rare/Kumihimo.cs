using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using WarframeMod.Code.Character;
using WarframeMod.Code.Extensions;
using WarframeMod.Code.Powers;

namespace WarframeMod.Code.Cards.Rare;

public class Kumihimo() : WarframeModCard(1, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
{
    protected override HashSet<CardTag> CanonicalTags => [(CardTag)WarframeModCardTag.Element];
	protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        ElementData.GetStaticHoverTip()
    ];
	protected override IEnumerable<DynamicVar> CanonicalVars => [
		new DynamicVar("Choices", 2m),
		new DynamicVar("Chances", 3m)
	];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        HashSet<int> costs = new();
        int costSum = 0;
        ElementData elements = new();
        for (int i = 0; i < base.DynamicVars["Chances"].IntValue; i++)
        {
            List<CardModel> cards = CardFactory.GetDistinctForCombat(base.Owner, from c in ModelDb.CardPool<WarframeModCardPool>().GetUnlockedCards(base.Owner.UnlockState, base.Owner.RunState.CardMultiplayerConstraint)
			where (c.GetType() != typeof(Kumihimo)) && (c.Tags.Contains((CardTag)WarframeModCardTag.Element) || c.GetElements().Amount > 0) && (c.Rarity == CardRarity.Common || c.Rarity == CardRarity.Uncommon || c.Rarity == CardRarity.Rare)
			select c, base.DynamicVars["Choices"].IntValue, base.Owner.RunState.Rng.CombatCardGeneration)
            .ToList();
            if (base.DynamicVars["Choices"].IntValue > 3)
            {
                foreach (CardModel chosenCard in await CardSelectCmd.FromSimpleGrid(choiceContext, cards, base.Owner, new CardSelectorPrefs(new LocString("relics", "CHOICES_PARADOX.selectionScreenPrompt"), 1)))
                {
                    await CardPileCmd.AddGeneratedCardToCombat(chosenCard, PileType.Hand, base.Owner);
                    int cost = chosenCard.EnergyCost.GetAmountToSpend();
                    costs.Add(cost);
                    costSum += cost;
                    elements += chosenCard.GetElements();
                }
            }
            else
            {
                CardModel? chosenCard = await CardSelectCmd.FromChooseACardScreen(choiceContext, cards, base.Owner, canSkip: true);
                if (chosenCard != null)
                {
                    int cost = chosenCard.EnergyCost.GetAmountToSpend();
                    costs.Add(cost);
                    costSum += cost;
                    elements += chosenCard.GetElements();
                    await CardPileCmd.AddGeneratedCardToCombat(chosenCard, PileType.Hand, base.Owner);
                }
                else
                {
                    // Not making a choice is a choice.
                    costs.Add(-1);
                }             
            }

        }
        await DamageCmd.Attack(costSum).FromCard(this, cardPlay)
			.TargetingAllOpponents(base.CombatState)
			.WithHitFx("vfx/vfx_attack_slash")
			.Execute(choiceContext);
        if (costs.Count == 1 && !costs.Contains(-1))
        {
            foreach (Creature hittableEnemy in base.CombatState.HittableEnemies)
            {
                await elements.Apply(choiceContext, hittableEnemy, base.Owner.Creature, this);
            }
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["Choices"].UpgradeValueBy(1m);
    }
}
