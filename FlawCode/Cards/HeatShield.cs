using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using Flaw.FlawCode.Orbs;
using Flaw.FlawCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Orbs;

namespace Flaw.FlawCode.Cards;
[Pool(typeof(FlawCardPool))]
public class HeatShield() : CustomCardModel(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.None];
    
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("HeatShieldCount", 3)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Burn>()];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        MegaCrit.Sts2.Core.Entities.Cards.CardPlay play)
    {
        await PowerCmd.Apply<HeatShieldPower>(Owner.Creature,DynamicVars["HeatShieldCount"].PreviewValue, Owner.Creature, this);
    }
    
    protected override void OnUpgrade() => DynamicVars["HeatShieldCount"].UpgradeValueBy(2M);

}