using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Patches.Content;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using Flaw.FlawCode.Extensions;
using Flaw.FlawCode.Orbs;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;

namespace Flaw.FlawCode.Cards;

[Pool(typeof(FlawCardPool))]
public class FutureProof(): CustomCardModel(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.None];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Deplete", 2M).WithTooltip()
    ];
    
    protected override HashSet<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromOrb<WarpingOrb>()];
    
    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Entities.Cards.CardPlay play)
    {
        
    }

}