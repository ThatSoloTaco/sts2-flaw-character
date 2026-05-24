using BaseLib.Abstracts;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using Flaw.FlawCode.Orbs;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Orbs;

namespace Flaw.FlawCode.Relics;

[Pool(typeof(FlawRelicPool))]
public class StabilizingCell: CustomRelicModel
{

    public override RelicRarity Rarity => RelicRarity.Starter;
    
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        ..new IHoverTip[3]{
            HoverTipFactory.FromOrb<DecayingOrb>(),
            HoverTipFactory.Static(StaticHoverTip.Channeling),
            HoverTipFactory.FromOrb<PlasmaOrb>()
        }];

    public override async Task AfterOrbChanneled(PlayerChoiceContext choiceContext, Player player, OrbModel orb)
    {
        StabilizingCell stabilizingCell = this;
        if (orb is DecayingOrb)
        {
            await OrbCmd.Replace(orb, ModelDb.Orb<PlasmaOrb>().ToMutable(0), stabilizingCell.Owner);
        }
    }
}