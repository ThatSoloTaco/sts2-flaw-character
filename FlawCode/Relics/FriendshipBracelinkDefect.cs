using BaseLib.Abstracts;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.RelicPools;
using MegaCrit.Sts2.Core.Runs;

namespace Flaw.FlawCode.Relics;

[Pool(typeof(DefectRelicPool))]
public class FriendshipBracelinkDefect: CustomRelicModel
{
    public override CardCreationOptions ModifyCardRewardCreationOptions(
        Player player,
        CardCreationOptions options)
    {
        if (this.Owner != player || options.Flags.HasFlag((Enum) CardCreationFlags.NoCardPoolModifications))
            return options;
        List<CardModel> list1 = options.GetPossibleCards(player).ToList<CardModel>();
        List<CardModel> list2 = ModelDb.CardPool<FlawCardPool>().GetUnlockedCards(player.UnlockState, player.RunState.CardMultiplayerConstraint).ToList<CardModel>();
        if (options.Flags.HasFlag((Enum) CardCreationFlags.NoRarityModification))
        {
            HashSet<CardRarity> allowedRarities = options.GetPossibleCards(player).Select<CardModel, CardRarity>((Func<CardModel, CardRarity>) (c => c.Rarity)).ToHashSet<CardRarity>();
            list2 = list2.Where<CardModel>((Func<CardModel, bool>) (c => allowedRarities.Contains(c.Rarity))).ToList<CardModel>();
        }
        foreach (CardModel cardModel in list2)
        {
            if (!list1.Contains(cardModel))
                list1.Add(cardModel);
        }
        return options.WithCustomPool((IEnumerable<CardModel>) list1);
    }

    public override RelicRarity Rarity => RelicRarity.Rare;
}