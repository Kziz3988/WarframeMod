using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using WarframeMod.Code.Extensions;
using WarframeMod.Code.Powers.Debuff;

namespace WarframeMod.Code.Powers.Buff;

public sealed class SpectralScreamPower : WarframeModPower
{
	public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    private ModelId? _elementId;
    private LocString? _elementTitle;

    public ModelId ElementId
    {
        get
        {
            return _elementId ?? ModelDb.Power<HeatPower>().Id;
        }
        set
        {
            AssertMutable();
            _elementId = value;
            ElementTitle = ModelDb.GetById<PowerModel>(_elementId).Title;
        }
    }

    public LocString ElementTitle
    {
        get
        {
            return _elementTitle ?? ModelDb.Power<HeatPower>().Title;
        }
        set
        {
            AssertMutable();
            _elementTitle = value;
            ((StringVar)base.DynamicVars["Element"]).StringValue = _elementTitle.GetFormattedText();
            InvokeDisplayAmountChanged();
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new StringVar("Element", ElementTitle.GetFormattedText())
    ];

	protected override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[]{
        GetExtraHoverTip(),
        ElementData.GetStaticHoverTip()
    }.Concat(ModelDb.GetById<PowerModel>(ElementId).GetHoverTips());

    protected override HoverTip GetExtraHoverTip()
	{
		StringBuilder stringBuilder = new();
		LocString locString = ExtraDescription;
		locString.Add("Amount", base.Amount);
        locString.Add(base.DynamicVars["Element"]);
        locString.Add("OwnerName", base.Owner.Name);
        locString.Add("OwnerIsMe", LocalContext.IsMe(base.Owner));
		DynamicVars.AddTo(locString);
		stringBuilder.Append(locString.GetFormattedText());
		return new HoverTip(this, stringBuilder.ToString(), true);
	}

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != base.Owner.Player)
        {
            return;
        }
        Creature? target = base.Owner.Player.RunState.Rng.CombatTargets.NextItem(base.CombatState.HittableEnemies);
        if (target == null)
        {
            return;
        }
        await WarframeModPower.Apply(ModelDb.GetById<PowerModel>(ElementId).GetType(), choiceContext, target, base.Amount, base.Owner, null);
    }

    public override Task AfterPowerAmountChanged(PlayerChoiceContext choiceContext, PowerModel power, decimal amount, Creature? applier, CardModel? cardSource)
    {
        if (applier != base.Owner || amount <= 0 || !power.IsElement() || !power.Owner.IsEnemy)
        {
            return Task.CompletedTask;
        }
        ElementId = power.Id;
        return Task.CompletedTask;
    }
}
