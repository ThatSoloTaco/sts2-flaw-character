using System.Diagnostics;
using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using Flaw.FlawCode.Orbs;
using Flaw.FlawCode.Powers;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace Flaw.FlawCode.Cards;

[Pool(typeof(FlawCardPool))]
public class SeeringClaws(): CustomCardModel(0, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
{ 
    protected override HashSet<CardTag> CanonicalTags => [CardTag.None];

    protected override HashSet<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Burn>()];
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(3M, ValueProp.Move),
        new DynamicVar("BurnCount", 2)
    ];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay.Target).Execute(choiceContext);
        for (int i = 0; i < DynamicVars["BurnCount"].BaseValue; i++)
        {
            Debug.Assert(CombatState != null, nameof(CombatState) + " != null");
            if (!Owner.HasPower<HeatShieldPower>())
            {
                CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(
                    (CardModel)CombatState.CreateCard<Burn>(Owner),
                    PileType.Hand, true, CardPilePosition.Top));
            }
            else
            {
                CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat(
                    (CardModel)CombatState.CreateCard<Burn>(Owner),
                    PileType.Discard, true, CardPilePosition.Top));
            }
        }
        
        
        await Cmd.Wait(0.25f);
    }
    
    protected override PileType GetResultPileType()
    {
        PileType resultPileType = base.GetResultPileType();
        return resultPileType != PileType.Discard ? resultPileType : PileType.Hand;
    }

    protected override void OnUpgrade() => this.DynamicVars["BurnCount"].UpgradeValueBy(-1);
}