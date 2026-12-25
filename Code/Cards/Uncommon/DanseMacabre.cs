using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using WarframeMod.Code.Powers.Debuff;

namespace WarframeMod.Code.Cards.Uncommon;

public class DanseMacabre() : WarframeModCard(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{
	protected override HashSet<CardTag> CanonicalTags => [(CardTag)WarframeModCardTag.Element];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.Static(StaticHoverTip.Block),
        HoverTipFactory.FromPower<CorrosivePower>(),
        HoverTipFactory.FromPower<MagneticPower>(),
        HoverTipFactory.FromPower<GasPower>()
    ];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(9m, ValueProp.Move),
        new PowerVar<CorrosivePower>(1m),
        new PowerVar<MagneticPower>(1m),
        new PowerVar<GasPower>(2m)
	];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay).Targeting(cardPlay.Target)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        if (cardPlay.Target.Block > 0)
        {
            await PowerCmd.Apply<CorrosivePower>(choiceContext, cardPlay.Target, base.DynamicVars["CorrosivePower"].BaseValue, base.Owner.Creature, this);
            await PowerCmd.Apply<MagneticPower>(choiceContext, cardPlay.Target, base.DynamicVars["MagneticPower"].BaseValue, base.Owner.Creature, this);
        }
        else
        {
            await PowerCmd.Apply<GasPower>(choiceContext, cardPlay.Target, base.DynamicVars["GasPower"].BaseValue, base.Owner.Creature, this);
        }
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars["CorrosivePower"].UpgradeValueBy(1m);
        base.DynamicVars["MagneticPower"].UpgradeValueBy(1m);
        base.DynamicVars["GasPower"].UpgradeValueBy(2m);
    }
}
