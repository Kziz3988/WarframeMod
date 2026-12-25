using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using WarframeMod.Code.Cards.Token;
using WarframeMod.Code.Character;
using WarframeMod.Code.Powers.Buff;

namespace WarframeMod.Code.Cards.Ancient;

[Pool(typeof(ExcaliburCardPool))]
public class Reservoirs() : WarframeModCard(1, CardType.Power, CardRarity.Ancient, TargetType.Self)
{
	private static List<CardModel>? _cards;
	public static List<CardModel> Cards
	{
		get
		{
			if (_cards == null)
			{
				_cards = [
					ModelDb.Card<VitalityReservoir>(),
					ModelDb.Card<HasteReservoir>(),
					ModelDb.Card<ShockReservoir>(),
					ModelDb.Card<FusedReservoir>()
				];
			}
			return _cards;
		}
	}
	public static readonly HashSet<Type> PowerTypes = [
		typeof(VitalityMoltPower),
		typeof(HasteMoltPower),
		typeof(ShockMoltPower),
		typeof(FusedMoltPower)
	];
	protected override IEnumerable<IHoverTip> ExtraHoverTips => [
		HoverTipFactory.FromCard<VitalityReservoir>(IsUpgraded),
		HoverTipFactory.FromCard<HasteReservoir>(IsUpgraded),
		HoverTipFactory.FromCard<ShockReservoir>(IsUpgraded),
		HoverTipFactory.FromCard<FusedReservoir>(IsUpgraded)
	];
	protected override IEnumerable<DynamicVar> CanonicalVars => [new CardsVar(1)];
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
		if (base.IsUpgraded)
        {
            await PowerCmd.Apply<ReservoirsUpgradedPower>(choiceContext, base.Owner.Creature, base.DynamicVars.Cards.BaseValue, base.Owner.Creature, this);
        }
        else
        {
            await PowerCmd.Apply<ReservoirsPower>(choiceContext, base.Owner.Creature, base.DynamicVars.Cards.BaseValue, base.Owner.Creature, this);
        }
    }
}
