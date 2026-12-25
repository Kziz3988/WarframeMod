using System;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Rewards;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace WarframeMod.Code.Relics.Ancient;

public sealed class RequiemUltimatum : WarframeModRelic
{
	public override RelicRarity Rarity => RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Multiplier", 3m),
        new DynamicVar("TotalGold", 0m),
        new StringVar("IsTriggered")
    ];

    private int _isTriggered = 0;
    private int _goldLost = 0;

	[SavedProperty(SerializationCondition.AlwaysSave, -1)]
    public int IsTriggered
    {
		get
		{
			return _isTriggered;
		}
		set
		{
			AssertMutable();
			_isTriggered = value;
            InvokeDisplayAmountChanged();
            ((StringVar)base.DynamicVars["IsTriggered"]).StringValue = Convert.ToBoolean(_isTriggered) ? "Placeholder" : string.Empty;
		}
    }

    [SavedProperty(SerializationCondition.AlwaysSave, 1)]
    public int GoldLost
    {
        get
        {
            return _goldLost;
        }
        set
        {
            AssertMutable();
            _goldLost = value;
            InvokeDisplayAmountChanged();
            base.DynamicVars["TotalGold"].BaseValue = DisplayAmount;
        }
    }

    public override bool ShowCounter => IsTriggered == 0;

    public override int DisplayAmount => GoldLost * base.DynamicVars["Multiplier"].IntValue;

    public override bool IsUsedUp => IsTriggered > 0;

    public override decimal ModifyGoldGained(Player player, decimal amount)
    {
        if (player == base.Owner && !IsUsedUp)
        {
            GoldLost += (int)amount;
            Flash();
            PlayerCmd.LoseGold(amount, base.Owner);
            return 0m;
        }
        return amount;
    }

    public override bool TryModifyRewards(Player player, List<Reward> rewards, AbstractRoom? room)
	{
        if (IsUsedUp)
        {
            return false;
        }
		if (player != base.Owner)
		{
			return false;
		}
		if (room == null || room.RoomType != RoomType.Elite)
		{
			return false;
		}
		if (base.Owner.RunState.CurrentActIndex != 0)
		{
			return false;
		}
		if (IsTriggered > 0)
		{
			return false;
		}
		Flash();
		rewards.Add(new GoldReward(GoldLost * base.DynamicVars["Multiplier"].IntValue, player));
		IsTriggered = 1;
		return true;
	}
}
