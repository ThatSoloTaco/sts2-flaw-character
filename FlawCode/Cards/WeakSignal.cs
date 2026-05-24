using BaseLib.Abstracts;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Characters;
using MegaCrit.Sts2.Core.ValueProps;

namespace Flaw.FlawCode.Cards;

[Pool(typeof(FlawCardPool))]
public class WeakSignal(): CustomCardModel(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        WeakSignal weakSignal = this;
        CardPoolModel list1 = weakSignal.Owner.UnlockState.CharacterCardPools.Where<CardPoolModel>((Func<CardPoolModel, bool>) (c => c.Title == "defect")).First();
        IEnumerable<CardModel> cards = list1.AllCards.Where<CardModel>((Func<CardModel, bool>) (c => c.Type == CardType.Skill && c.Rarity == CardRarity.Common));
        CardModel cardModel = CardFactory.GetDistinctForCombat(weakSignal.Owner, cards, 1, weakSignal.Owner.RunState.Rng.CombatCardGeneration).First();

        CardPileAddResult combat = await CardPileCmd.AddGeneratedCardToCombat(cardModel, PileType.Hand, true);
    }

    protected override void OnUpgrade() => this.RemoveKeyword(CardKeyword.Exhaust);
}