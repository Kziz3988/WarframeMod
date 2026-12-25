using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.ValueProps;
using WarframeMod.Code.Cards;
using WarframeMod.Code.Cards.Event;
using WarframeMod.Code.Extensions;

namespace WarframeMod.Code.RestSite;

public sealed class CycleRestSiteOption(Player owner) : CustomRestSiteOption(owner)
{
    public override string OptionId => "WARFRAMEMOD-CYCLE";

    public override string? CustomIconPath => "option_cycle.png".RestSiteUiPath();

    private decimal _damage = 3m;
    
    public override LocString Description
	{
		get
		{
			if (IsEnabled)
			{
				LocString locString = new LocString("rest_site_ui", "OPTION_" + OptionId + ".description");
				locString.Add("Damage", _damage);
				return locString;
			}
			return new LocString("rest_site_ui", "OPTION_" + OptionId + ".descriptionDisabled");
		}
	}

    public override bool IsEnabled => base.Owner.Deck.Cards.Count(c => c is Riven) > 0;

    public override async Task<bool> OnSelect()
    {
        await CreatureCmd.Damage(new ThrowingPlayerChoiceContext(), base.Owner.Creature, _damage, ValueProp.Unblockable | ValueProp.Unpowered, null, null);
        if ((await CardSelectCmd.FromDeckGeneric(base.Owner, new CardSelectorPrefs(CardSelectorPrefs.TransformSelectionPrompt, 1), c => c.GetType() == typeof(Riven)))
            .ToList().FirstOrDefault() is not Riven riven)
        {
            return false;
        }
        Riven newRiven = base.Owner.RunState.CreateCard<Riven>(base.Owner);
        newRiven.Cycle(base.Owner.PlayerRng.Rewards);
        await WarframeModCard.TransformTo(riven, newRiven);
        return true;
    }
}