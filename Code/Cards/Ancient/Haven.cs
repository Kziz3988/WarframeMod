using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using WarframeMod.Code.Character;
using WarframeMod.Code.Powers.Buff;

namespace WarframeMod.Code.Cards.Ancient;

[Pool(typeof(MagCardPool))]
public class Haven() : WarframeModCard(2, CardType.Power, CardRarity.Ancient, TargetType.Self)
{
	protected override HashSet<CardTag> CanonicalTags => [(CardTag)WarframeModCardTag.Element];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<ShieldPower>()
	];
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("ShieldCapacity", 5m),
        new DynamicVar("ShieldRecharge", 2m)
    ];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await ShieldPower.ApplyShield(base.Owner.Creature, 0, base.DynamicVars["ShieldCapacity"].IntValue, base.DynamicVars["ShieldRecharge"].IntValue, base.Owner.Creature, this);
		await PowerCmd.Apply<HavenPower>(choiceContext, base.Owner.Creature, 1m, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["ShieldCapacity"].UpgradeValueBy(5m);
    }
}
