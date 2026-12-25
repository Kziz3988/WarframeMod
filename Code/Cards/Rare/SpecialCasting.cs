using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using WarframeMod.Code.Powers;
using WarframeMod.Code.Powers.Buff;

namespace WarframeMod.Code.Cards.Rare;

public class SpecialCasting() : WarframeModCard(2, CardType.Power, CardRarity.Rare, TargetType.Self)
{
	protected override HashSet<CardTag> CanonicalTags => [(CardTag)WarframeModCardTag.Element];
	protected override IEnumerable<IHoverTip> ExtraHoverTips => new IHoverTip[]{
        ElementData.GetStaticHoverTip()
    }.Concat(SecondaryElementData.GetStaticHoverTips());
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
		await PowerCmd.Apply<SpecialCastingPower>(choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
    }
}
