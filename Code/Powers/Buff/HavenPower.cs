using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace WarframeMod.Code.Powers.Buff;

public sealed class HavenPower : WarframeModPower
{
    private ShieldPower? shield = null;

	public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

	protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        GetExtraHoverTip(),
		HoverTipFactory.FromPower<ShieldPower>()
	];

    protected override HoverTip GetExtraHoverTip()
	{
		StringBuilder stringBuilder = new();
		LocString locString = ExtraDescription;
        locString.Add("Amount", base.Amount);
		locString.Add("Damage", (shield?.TotalShield ?? 0) * base.Amount);
        locString.Add("OwnerName", base.Owner.Name);
        locString.Add("OwnerIsMe", LocalContext.IsMe(base.Owner));
		DynamicVars.AddTo(locString);
		stringBuilder.Append(locString.GetFormattedText());
		return new HoverTip(this, stringBuilder.ToString(), true);
	}

    public override Task AfterApplied(Creature? applier, CardModel? cardSource)
    {
        shield = base.Owner.GetPower<ShieldPower>();
        if (shield != null)
        {
            shield.OnShieldChanged += AfterShieldChanged;
        }
        return Task.CompletedTask;
    }

    private void AfterShieldChanged(ShieldPower power, ShieldData old, ShieldData current)
    {
        if (power.Owner != base.Owner)
        {
            return;
        }
        InvokeDisplayAmountChanged();
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (participants.Contains(base.Owner))
        {
            int amount = shield?.TotalShield ?? 0;
            await CreatureCmd.Damage(choiceContext, base.CombatState.HittableEnemies, base.Amount * amount, ValueProp.Unpowered, base.Owner);
        }
    }

    public override Task AfterCombatEnd(CombatRoom room)
    {
        shield = base.Owner.GetPower<ShieldPower>();
        if (shield != null)
        {
            shield.OnShieldChanged -= AfterShieldChanged;
        }
        return Task.CompletedTask;
    }

    public override Task AfterRemoved(Creature oldOwner)
    {
        shield = oldOwner.GetPower<ShieldPower>();
        if (shield != null)
        {
            shield.OnShieldChanged -= AfterShieldChanged;
        }
        return Task.CompletedTask;
    }
}
