using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using WarframeMod.Code.Extensions;

namespace WarframeMod.Code.Powers.Debuff;

public partial class RadiationPower : WarframeModPower
{
	public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeAttack(AttackCommand command)
    {
        if (command.Attacker != base.Owner)
        {
            return;
        }
        var calculatedVar = command.GetCalculatedDamageVar();
        int hitCount = command.GetBaseHitCount();
        List<Creature> targets = [];
        IEnumerable<Creature> source;
        source = base.Owner.IsPlayer ? base.CombatState.PlayerCreatures : base.CombatState.HittableEnemies;
        foreach (Creature creature in source)
        {
            if (creature == base.Owner)
            {
                continue;
            }
            targets.Add(creature);
        }
        if (calculatedVar == null)
        {
            for (int i = 0; i < hitCount; i++)
            {
                decimal damage = command.GetBaseDamagePerHit();
                await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), targets, damage, ValueProp.Unpowered, base.Owner);
            }
        }
        else
        {
            for (int i = 0; i < hitCount; i++)
            {
                foreach (Creature creature in targets)
                {
                    decimal damage = calculatedVar.Calculate(creature);
                    await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), creature, damage, ValueProp.Unpowered, base.Owner);
                }
            }
        }
    }

    public override async Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (!participants.Contains(base.Owner))
		{
			return;
		}
		if (base.Owner.IsAlive)
		{
			await PowerCmd.Decrement(this);
		}
		else
		{
			await Cmd.CustomScaledWait(0.1f, 0.25f);
		}
    }
}
