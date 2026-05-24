using BaseLib.Abstracts;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using Flaw.FlawCode.Orbs;
using Flaw.FlawCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.ValueProps;

namespace Flaw.FlawCode.Cards;

[Pool(typeof(FlawCardPool))]
public class EmergencyCoolant() : CustomCardModel(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];
    protected override HashSet<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromOrb<MoltenOrb>(), HoverTipFactory.Static(StaticHoverTip.Channeling)];
    

    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        List<CardModel> list = GetBurns(Owner).ToList<CardModel>();
        int statusCount = list.Count();
        foreach (CardModel card2 in list)
            await CardCmd.Exhaust(choiceContext, card2);
        
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await OrbCmd.Channel<MoltenOrb>(choiceContext, Owner); 
        
        await PowerCmd.Apply<IncendiaryPower>(Owner.Creature, statusCount, Owner.Creature, this);

    }

    private static IEnumerable<CardModel> GetBurns(Player owner)
    {
        return owner.PlayerCombatState.AllCards.Where<CardModel>((Func<CardModel, bool>) (c =>  c.Title.Equals(ModelDb.Card<Burn>().Title) && c.Pile.Type != PileType.Exhaust));
    }

}