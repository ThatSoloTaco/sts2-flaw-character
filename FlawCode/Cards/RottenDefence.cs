using BaseLib.Abstracts;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using Flaw.FlawCode.Orbs;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Flaw.FlawCode.Cards;

[Pool(typeof(FlawCardPool))]
public class RottenDefence() : CustomCardModel(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override HashSet<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Channeling),
        HoverTipFactory.FromOrb<DecayingOrb>()];
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        (DynamicVar) new BlockVar(8M, ValueProp.Move)];
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.TriggerAnim(Owner.Creature, "Cast", Owner.Character.CastAnimDelay);
        await OrbCmd.Channel<DecayingOrb>(choiceContext, Owner); 
        Decimal num = await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);
        
    }
    protected override void OnUpgrade() => this.DynamicVars.Block.UpgradeValueBy(2M);
}