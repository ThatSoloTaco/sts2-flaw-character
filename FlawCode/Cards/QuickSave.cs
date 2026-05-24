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
using MegaCrit.Sts2.Core.ValueProps;

namespace Flaw.FlawCode.Cards;

[Pool(typeof(FlawCardPool))]

public class QuickSave() : CustomCardModel(1, CardType.Skill, CardRarity.Common, TargetType.Self)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.None];
    protected override HashSet<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.Static(StaticHoverTip.Evoke),
        HoverTipFactory.Static(StaticHoverTip.Channeling)
    ];


    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        QuickSave quickSave = this;
        if (quickSave.Owner.PlayerCombatState.OrbQueue.Orbs.Count <= 0)
            return;
        OrbModel evokedOrb = quickSave.Owner.PlayerCombatState.OrbQueue.Orbs[0];
        await CreatureCmd.TriggerAnim(quickSave.Owner.Creature, "Cast", quickSave.Owner.Character.CastAnimDelay);
        await OrbCmd.EvokeNext(choiceContext, quickSave.Owner, true);
        await Cmd.CustomScaledWait(0.15f, 0.25f);
        await CreatureCmd.TriggerAnim(quickSave.Owner.Creature, "Cast", quickSave.Owner.Character.CastAnimDelay);
        await OrbCmd.Channel(choiceContext, evokedOrb, quickSave.Owner);


    }

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);
}