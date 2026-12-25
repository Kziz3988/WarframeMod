using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using WarframeMod.Code.Cards.Ancient;
using WarframeMod.Code.Cards.Token;

namespace WarframeMod.Code.Powers.Buff;

public sealed class ReservoirsPower : WarframeModPower
{
	public override PowerType Type => PowerType.Buff;
	public override PowerStackType StackType => PowerStackType.Counter;
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromCard<VitalityReservoir>(),
		HoverTipFactory.FromCard<HasteReservoir>(),
		HoverTipFactory.FromCard<ShockReservoir>(),
		HoverTipFactory.FromCard<FusedReservoir>()
    ];

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (!participants.Contains(base.Owner) || base.Owner.Player == null)
        {
            return;
        }
        CardModel? cardModel = CardFactory.GetDistinctForCombat(base.Owner.Player, Reservoirs.Cards, 1, base.Owner.Player.RunState.Rng.CombatCardGeneration).FirstOrDefault();
		if (cardModel != null)
		{
			await CardPileCmd.AddGeneratedCardToCombat(cardModel, PileType.Hand, base.Owner.Player);
		}
    }

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (power.Owner != base.Owner || !Reservoirs.PowerTypes.Contains(power.GetType()))
        {
            return;
        }
        List<PowerModel> powers = [];
        foreach (PowerModel p in base.Owner.Powers)
        {
            if (Reservoirs.PowerTypes.Contains(p.GetType()))
            {
                powers.Add(p);
            }
        }
        for (int i = 0; i < powers.Count - 3; i++)
        {
            await PowerCmd.Remove(powers[i]);
        }
    }
}
