using BaseLib.Abstracts;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using Flaw.FlawCode.Orbs;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Orbs;

namespace Flaw.FlawCode.Cards;

[Pool(typeof(FlawCardPool))]
public class BatteryLeak(): CustomCardModel(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.None];
    protected override HashSet<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Channeling),
        HoverTipFactory.FromOrb<DecayingOrb>()];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Entities.Cards.CardPlay play)
    {
        BatteryLeak batteryLeak = this;
        await CreatureCmd.TriggerAnim(batteryLeak.Owner.Creature, "Cast", batteryLeak.Owner.Character.CastAnimDelay);
        await OrbCmd.Channel<DecayingOrb>(choiceContext, batteryLeak.Owner); 
    }

    protected override void OnUpgrade()
     {
         EnergyCost.UpgradeBy(-1);
     }
 }