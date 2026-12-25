using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;
using WarframeMod.Code.Powers.Buff;

namespace WarframeMod.Code.Powers.Debuff;

public partial class MagneticPower : WarframeModPower
{
    private ShieldPower? shield = null;
    
	public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.Static(StaticHoverTip.Block),
        HoverTipFactory.FromPower<ShieldPower>(),
        HoverTipFactory.FromPower<ElectricityPower>(),
        StunIntent.GetStaticHoverTip()
    ];

    public override decimal ModifyDamageMultiplicative(Creature? target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay)
    {
        if (target != base.Owner)
        {
            return 1m;
        }
        if (!props.IsPoweredAttack())
        {
            return 1m;
        }
        if (cardSource?.Type != CardType.Attack)
        {
            return 1m;
        }
        if (base.Owner.Block <= 0 && (shield == null || shield.TotalShield <= 0))
        {
            return 1m;
        }
        return 2m;
    }

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        shield = base.Owner.GetPower<ShieldPower>();
        if (shield != null)
        {
            shield.OnShieldDamaged += AfterShieldDamaged;
        }
        return Task.CompletedTask;
    }

    private void AfterShieldDamaged(ShieldPower shield, int amount, Creature? dealer, CardModel? cardSource)
    {
        if (shield.Owner != base.Owner || shield.TotalShield > 0)
        {
            return;
        }
        PowerCmd.Apply<ElectricityPower>(new ThrowingPlayerChoiceContext(), base.Owner, 1m, null, null);
    }

    public override async Task AfterBlockBroken(PlayerChoiceContext choiceContext, Creature target, Creature? breaker)
    {
        if (target != base.Owner)
        {
            return;
        }
        await PowerCmd.Apply<ElectricityPower>(choiceContext, base.Owner, 1m, null, null);
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(base.Owner))
		{
			return;
		}
		if (base.Owner.IsAlive)
		{
			await PowerCmd.Decrement(this);
		}
		else
		{
			await Cmd.CustomScaledWait(0.1f, 0.25f);
		}
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        shield = base.Owner.GetPower<ShieldPower>();
        if (shield != null)
        {
            shield.OnShieldDamaged -= AfterShieldDamaged;
        }
        return Task.CompletedTask;
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        shield = oldOwner.GetPower<ShieldPower>();
        if (shield != null)
        {
            shield.OnShieldDamaged -= AfterShieldDamaged;
        }
        return Task.CompletedTask;
    }
}
