using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace WarframeMod.Code.Relics.Ancient;

public sealed class Vosfor : WarframeModRelic
{
	public override RelicRarity Rarity => RelicRarity.Ancient;

    public override bool HasUponPickupEffect => true;

	protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Relics", 2m),
        new StringVar("StarterRelic"),
        new StringVar("Character")
    ];

    private ModelId? _starterRelic;

    private ModelId? _character;

    private List<IHoverTip> _extraHoverTips = [];

    [SavedProperty]
	public ModelId? StarterRelic
	{
		get
		{
			return _starterRelic;
		}
		set
		{
			AssertMutable();
			if (_starterRelic != null)
			{
				throw new InvalidOperationException("Recursive Core setup called twice!");
			}
			_starterRelic = value;
			if (_starterRelic != null)
			{
				RelicModel relicModel = SaveUtil.RelicOrDeprecated(_starterRelic);
				_extraHoverTips.AddRange(relicModel.HoverTips);
				((StringVar)base.DynamicVars["StarterRelic"]).StringValue = relicModel.Title.GetFormattedText();
			}
		}
	}

    [SavedProperty]
	public ModelId? Character
	{
		get
		{
			return _character;
		}
		set
		{
			AssertMutable();
			if (_character != null)
			{
				throw new InvalidOperationException("Recursive Core setup called twice!");
			}
			_character = value;
            if (_character != null)
			{
                CharacterModel characterModel = SaveUtil.CharacterOrDeprecated(_character);
				((StringVar)base.DynamicVars["Character"]).StringValue = characterModel.Title.GetFormattedText();
			}
		}
	}

    private RelicModel? GetStarterRelic(Player p)
	{
		return p.Relics.FirstOrDefault(r => r.Rarity == RelicRarity.Starter);
	}

    public bool SetupForPlayer(Player player)
	{
		AssertMutable();
		RelicModel? starterRelic = GetStarterRelic(player);
		if (starterRelic != null)
		{
			StarterRelic = starterRelic.Id;
            Character = player.Character.Id;
			return true;
		}
		return false;
	}

    public override async Task AfterObtained()
    {
        RelicModel? starterRelic = GetStarterRelic(base.Owner);
        if (starterRelic != null)
        {
            await RelicCmd.Remove(starterRelic);
        }
        for (int i = 0; i < base.DynamicVars["Relics"].IntValue; i++)
		{
			RelicModel relic = RelicFactory.PullNextRelicFromFront(base.Owner, RelicFactory.RollRarityForReward(base.Owner), r => base.Owner.Character.RelicPool.AllRelicIds.Contains(r.Id)).ToMutable();
			await RelicCmd.Obtain(relic, base.Owner);
		}
    }
}
