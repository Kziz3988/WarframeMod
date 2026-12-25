using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models.Powers;

namespace WarframeMod.Code.Powers.Buff;

public sealed class MetronomePower : WarframeModPower
{
	public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
	protected override IEnumerable<IHoverTip> ExtraHoverTips => [
		GetExtraHoverTip(),
		HoverTipFactory.FromPower<StrengthPower>(),
		HoverTipFactory.FromPower<InvisiblePower>()
	];

	protected override HoverTip GetExtraHoverTip()
	{
		StringBuilder stringBuilder = new();
		LocString locString = ExtraDescription;
        locString.Add("Amount", base.Amount);
        locString.Add("TempStrengthPower", TempStrengthPower);
		locString.Add("OwnerName", base.Owner.Name);
		locString.Add("OwnerIsMe", LocalContext.IsMe(base.Owner));
		DynamicVars.AddTo(locString);
		stringBuilder.Append(locString.GetFormattedText());
		return new HoverTip(this, stringBuilder.ToString(), true);
	}

    private decimal TempStrengthPower { get; set; }

    public override async Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
	{
		if (cardPlay.Player == base.Owner.Player)
		{
			switch (cardPlay.Card.Type)
            {
            case CardType.Attack:
                await PowerCmd.Apply<StrengthPower>(context, base.Owner, base.Amount, base.Owner, null);
                TempStrengthPower += base.Amount;
                break;
            case CardType.Skill:
                await CardPileCmd.Draw(context, base.Amount, base.Owner.Player);
                break;
			case CardType.Power:
                await PowerCmd.Apply<InvisiblePower>(context, base.Owner, base.Amount, base.Owner, null);
                break;
            }
		}
	}

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
		if (participants.Contains(base.Owner))
		{
            await PowerCmd.Apply<StrengthPower>(choiceContext, base.Owner, -TempStrengthPower, null, null);
			await PowerCmd.Remove(this);
		}
    }
}
