using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace WarframeMod.Code.Powers.Buff;

public sealed class CelestialTwinPower : WarframeModPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.ForEnergy(this)];
	public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(base.Owner.Player, "base.Owner.Player");
        if (cardPlay.Player.Creature == base.Owner && cardPlay.Card.EnergyCost.GetAmountToSpend() >= base.Amount)
        {
            CardType cardType = CardType.None;
            switch (cardPlay.Card.Type)
            {
                case CardType.Attack:
                    cardType = CardType.Skill;
                    break;
                case CardType.Skill:
                    cardType = CardType.Attack;
                    break;
            }
            if (cardType != CardType.None)
            {
                CardModel? card = PileType.Draw.GetPile(base.Owner.Player).Cards
                    .Where(c => c.Type == cardType && !c.Keywords.Contains(CardKeyword.Unplayable)).ToList()
                    .StableShuffle(base.Owner.Player.RunState.Rng.Shuffle)
                    .FirstOrDefault();
                if (card != null)
                {
                    await CardCmd.AutoPlay(context, card, null);
                }
            }
        }
    }
}
