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
using MegaCrit.Sts2.Core.ValueProps;

namespace WarframeMod.Code.Powers.Buff;

public sealed class BloodlettingRitePower : WarframeModPower
{
	public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
		GetExtraHoverTip(),
        HoverTipFactory.ForEnergy(this)
	];

    public const decimal HpLossPercent = 5;

    private decimal HpLossAmount
    {
        get
        {
            return Math.Floor(base.Owner?.CurrentHp * (HpLossPercent / 100) ?? 0);
        }
    }

	protected override HoverTip GetExtraHoverTip()
	{
		StringBuilder stringBuilder = new();
		LocString locString = ExtraDescription;
        locString.Add("Amount", base.Amount);
        locString.Add("HpLossPercent", HpLossPercent);
        locString.Add("HpLossAmount", HpLossAmount);
        locString.Add("OwnerName", base.Owner.Name);
        locString.Add("OwnerIsMe", LocalContext.IsMe(base.Owner));
		DynamicVars.AddTo(locString);
		stringBuilder.Append(locString.GetFormattedText());
		return new HoverTip(this, stringBuilder.ToString(), true);
	}

    public override async Task AfterSideTurnStart(CombatSide side, IReadOnlyList<Creature> participants, ICombatState combatState)
    {
        if (base.Owner.Player != null && participants.Contains(base.Owner))
        {
            await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), base.Owner, HpLossAmount, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, base.Owner, null, null);
            await PlayerCmd.GainEnergy(base.Amount, base.Owner.Player);
        }
    }
}
