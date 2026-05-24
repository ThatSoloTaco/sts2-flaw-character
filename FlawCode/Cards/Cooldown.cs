using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using Flaw.FlawCode.Orbs;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace Flaw.FlawCode.Cards;

[Pool(typeof(FlawCardPool))]
public class Cooldown(): CustomCardModel(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{ 
    public override bool GainsBlock => true;

    protected override HashSet<CardTag> CanonicalTags => [CardTag.Defend];

    protected override HashSet<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Burn>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[3]
    {
        (DynamicVar)new CalculationBaseVar(0M),
        (DynamicVar)new CalculationExtraVar(3M),
        (DynamicVar)new CalculatedBlockVar(ValueProp.Move).WithMultiplier((Func<CardModel, Creature, Decimal>) (
            (card, _) =>
            {
                if (card.Owner.PlayerCombatState != null)
                    return card.Owner.PlayerCombatState.AllCards
                        .Where<CardModel>(
                            (Func<CardModel, bool>)(card => card.Title.Equals(ModelDb.Card<Burn>().Title) && card.Pile.Type == PileType.Hand)).Count();
                return new Decimal(0);
            }))

    };
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        List<CardModel> list1 = Owner.PlayerCombatState.AllCards
            .Where<CardModel>(
                (Func<CardModel, bool>)(card => card.Title.Equals(ModelDb.Card<Burn>().Title) && card.Pile.Type == PileType.Hand)).ToList();
        int calcBlock = (int)((CalculatedVar)DynamicVars["CalculatedBlock"]).Calculate(cardPlay.Target);

        Log.Info(list1.Count()+ " ");
        foreach (CardModel card in list1)
            await CardCmd.Exhaust(choiceContext, card);
        await CreatureCmd.GainBlock(Owner.Creature, calcBlock, DynamicVars.CalculatedBlock.Props, cardPlay);
    }
    
    protected override void OnUpgrade() => this.DynamicVars["CalculationExtra"].UpgradeValueBy(1);

}