using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace WarframeMod.Code.Powers.Debuff;

public partial class EnergyVampirePower : WarframeModPower
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
		HoverTipFactory.ForEnergy(this)
	];

	public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
    public override PowerInstanceType InstanceType => PowerInstanceType.InstancedPerApplier;

    public override async Task AfterDeath(PlayerChoiceContext choiceContext, Creature creature, CardModel? source, bool wasRemovalPrevented, float deathAnimLength)
    {
        if (wasRemovalPrevented)
		{
			return;
		}
		if (creature != base.Owner)
        {
            return;
        }
		if (base.Applier?.Player == null)
		{
			return;
		}
		await PlayerCmd.GainEnergy(base.Amount, base.Applier.Player);
    }
}
