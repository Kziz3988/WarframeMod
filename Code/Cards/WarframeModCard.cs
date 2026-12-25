using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using WarframeMod.Code.Character;
using WarframeMod.Code.Extensions;
using MegaCrit.Sts2.Core.Entities.Cards;
using System.Threading.Tasks;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Combat;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Models;
using System;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace WarframeMod.Code.Cards;

[Pool(typeof(WarframeModCardPool))]
public abstract class WarframeModCard(int cost, CardType type, CardRarity rarity, TargetType target) :
    CustomCardModel(cost, type, rarity, target)
{
    //Image size:
    //Normal art: 1000x760 (Using 500x380 should also work, it will simply be scaled.)
    //Full art: 606x852
    public override string CustomPortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
    
    //Smaller variants of card images for efficiency:
    //Smaller variant of fullart: 250x350
    //Smaller variant of normalart: 250x190
    
    //Uses card_portraits/card_name.png as image path. These should be smaller images.
    public override string PortraitPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();
    public override string BetaPortraitPath => $"beta/{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".CardImagePath();

    public virtual string CustomOverlayPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.tscn".CardOverlayScenePath();

    public static async Task<T?> CreateInHand<T>(Player owner, ICombatState combatState, bool isUpgraded = false) 
        where T : WarframeModCard
    {
        return (await CreateInHand<T>(owner, 1, combatState, isUpgraded)).FirstOrDefault();
    }

    public static async Task<IEnumerable<T>> CreateInHand<T>(Player owner, int count, ICombatState combatState, bool isUpgraded = false) 
        where T : WarframeModCard
    {
        if (count == 0 || CombatManager.Instance.IsOverOrEnding)
        {
            return [];
        }
        
        List<T> cards = [];
        for (int i = 0; i < count; i++)
        {
            T card = combatState.CreateCard<T>(owner);
            if (isUpgraded)
            {
                CardCmd.Upgrade(card);
            }
            cards.Add(card);
        }
        
        await CardPileCmd.AddGeneratedCardsToCombat(cards.Cast<CardModel>().ToList(), PileType.Hand, owner);
        return cards;
    }

    public static CardModel? CreateCard(Type cardType, Player owner, ICombatState combatState)
    {
        var method = typeof(ICombatState).GetMethod("CreateCard", [typeof(Player)]);
        if (method != null)
        {
            var genericMethod = method.MakeGenericMethod(cardType);
            return (CardModel)genericMethod.Invoke(combatState, [owner]);
        }
        return null;
    }

    public static IHoverTip GetHoverTip(Type cardType, bool upgrade = false)
    {
        var method = typeof(HoverTipFactory).GetMethod("FromCard", [typeof(bool)]);
        if (method != null)
        {
            var genericMethod = method.MakeGenericMethod(cardType);
            return (IHoverTip)genericMethod.Invoke(null, [upgrade]);
        }
        
        throw new InvalidOperationException($"Failed to create hover tip for card type {cardType.Name}");
    }

    public static CardModel GetCard(Type cardType)
    {
        var method = typeof(ModelDb).GetMethod("Card", System.Type.EmptyTypes);
        if (method != null)
        {
            var genericMethod = method.MakeGenericMethod(cardType);
            return (CardModel)genericMethod.Invoke(null, null);
        }
        
        throw new InvalidOperationException($"Failed to get card of type {cardType.Name}");
    }

    public static async Task<CardPileAddResult?> TransformTo(CardModel original, CardModel replacement, CardPreviewStyle style = CardPreviewStyle.HorizontalLayout)
	{
		return await CardCmd.Transform(original, replacement, style);
	}
}