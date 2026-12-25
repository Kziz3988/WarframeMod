using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using WarframeMod.Code.Extensions;

namespace WarframeMod.Code.Powers.Buff;

public sealed class SpecialCastingPower : WarframeModPower
{
	public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Single;
    public override PowerInstanceType InstanceType => PowerInstanceType.Instanced;

	protected override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[]{
        ElementData.GetStaticHoverTip()
    }.Concat(SecondaryElementData.GetStaticHoverTips());

    public override async Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (applier != base.Owner || amount <= 0 || !power.IsElement() || !power.Owner.IsEnemy)
        {
            return;
        }
        List<PowerModel> powers = [];
        foreach (PowerModel p in power.Owner.Powers)
        {
            powers.Add(p);
        }
        foreach (PowerModel p in powers)
        {
            if (!p.IsElement() || p == power)
            {
                continue;
            }
            var elem = new SecondaryElementData(power, p);
            await WarframeModPower.Apply(elem.Type, choiceContext, power.Owner, 1m, base.Owner, null);
        }
    }
}
