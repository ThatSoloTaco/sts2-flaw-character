using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using Flaw.FlawCode.Orbs;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;

namespace Flaw.FlawCode.Cards;

[Pool(typeof(DefectCardPool))]
public class ExperimentalTech(): CustomCardModel(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.None];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar("Deplete", 0M).WithTooltip()
    ];
    
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];
    
    private static readonly ModelId[] experimentalOrbs = new ModelId[3]
    {
        ModelDb.GetId<DecayingOrb>(),
        ModelDb.GetId<WarpingOrb>(),
        ModelDb.GetId<MoltenOrb>(),
    };
    
    protected override HashSet<IHoverTip> ExtraHoverTips => [HoverTipFactory.Static(StaticHoverTip.Channeling)];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Entities.Cards.CardPlay play)
    {
        ExperimentalTech touchOfChaos = this;
      
        ArgumentNullException.ThrowIfNull((object) touchOfChaos.Owner.PlayerCombatState!, "incendiaryBeam.Owner.PlayerCombatState");
        int orbCount = touchOfChaos.Owner.PlayerCombatState.OrbQueue.Orbs.Count();

        int orbCapacity = touchOfChaos.Owner.PlayerCombatState.OrbQueue.Capacity;
        OrbCmd.RemoveSlots(touchOfChaos.Owner, orbCapacity);
        await OrbCmd.AddSlots(touchOfChaos.Owner, orbCapacity);
        
        if(touchOfChaos.IsUpgraded)
            await OrbCmd.Channel<GlassOrb>(choiceContext, touchOfChaos.Owner);
        
        await CreatureCmd.TriggerAnim(touchOfChaos.Owner.Creature, "Cast", touchOfChaos.Owner.Character.CastAnimDelay);

        OrbModel orbToChannel = ModelDb.GetById<OrbModel>(touchOfChaos.Owner.RunState.Rng.CombatOrbGeneration.NextItem<ModelId>((IEnumerable<ModelId>)experimentalOrbs)).ToMutable();
        for (int i = 0; i < orbCount; ++i)
            await OrbCmd.Channel(choiceContext, orbToChannel, touchOfChaos.Owner);
    }
}