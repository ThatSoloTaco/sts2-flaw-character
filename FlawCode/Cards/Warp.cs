using BaseLib.Abstracts;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using Flaw.FlawCode.Orbs;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Flaw.FlawCode.Cards;

[Pool(typeof(FlawCardPool))]
public class Warp(): CustomCardModel(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.Static(StaticHoverTip.Channeling),
        HoverTipFactory.FromOrb<WarpingOrb>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new RepeatVar(1)
    ];
    
    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        Warp warp = this;
        await CreatureCmd.TriggerAnim(warp.Owner.Creature, "Cast", warp.Owner.Character.CastAnimDelay);
        
        for (int i = 0; i < warp.DynamicVars.Repeat.IntValue; ++i)
        {
            await OrbCmd.Channel<WarpingOrb>(choiceContext, warp.Owner);
            await Cmd.Wait(0.25f);
        }
    }
    protected override void OnUpgrade() => this.DynamicVars.Repeat.UpgradeValueBy(1M);

}