using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using WarframeMod.Code.Powers.Debuff;

namespace WarframeMod.Code.Cards.Uncommon;

public class BlazingChakram() : WarframeModCard(3, CardType.Attack, CardRarity.Uncommon, TargetType.AllEnemies)
{
	protected override HashSet<CardTag> CanonicalTags => [(CardTag)WarframeModCardTag.Element];
	protected override IEnumerable<IHoverTip> ExtraHoverTips => [
		HoverTipFactory.FromPower<HeatPower>(),
        HoverTipFactory.Static(StaticHoverTip.Block),
		HoverTipFactory.ForEnergy(this)
	];
	protected override IEnumerable<DynamicVar> CanonicalVars => [
		new DamageVar(20m, ValueProp.Move),
		new PowerVar<HeatPower>(5m),
		new EnergyVar(1)
	];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        AttackCommand attack = await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this, cardPlay)
            .TargetingAllOpponents(base.CombatState!)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);
        IEnumerable<DamageResult> results = attack.Results.SelectMany(r => r);
		IEnumerable<Creature> hitTargets = results.Select(r => r.OriginalTarget).Distinct();
        int killCount = results.Where(r => r.WasTargetKilled).Select(r => r.OriginalTarget).Distinct().Count();
        int energyCount = base.IsUpgraded ? killCount : (killCount > 0 ? 1 : 0);
        await PlayerCmd.GainEnergy(base.DynamicVars.Energy.IntValue * energyCount, base.Owner);
        await PowerCmd.Apply<HeatPower>(choiceContext, hitTargets, base.DynamicVars["HeatPower"].BaseValue, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
		base.DynamicVars.Damage.UpgradeValueBy(4m);
        base.DynamicVars["HeatPower"].UpgradeValueBy(2m);
    }
}