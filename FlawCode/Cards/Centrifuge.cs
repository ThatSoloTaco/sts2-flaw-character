using BaseLib.Abstracts;
using BaseLib.Utils;
using Flaw.FlawCode.Orbs;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace Flaw.FlawCode.Cards;

[Pool(typeof(DefectCardPool))]
public class Centrifuge(): CustomCardModel(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.None];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new RepeatVar(1)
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

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Entities.Cards.CardPlay play)
    {
        Centrifuge centrifuge = this;
      
        ArgumentNullException.ThrowIfNull((object) centrifuge.Owner.PlayerCombatState!, "incendiaryBeam.Owner.PlayerCombatState");
        int orbSize = centrifuge.Owner.PlayerCombatState.OrbQueue.Orbs.Count();
        
        await CreatureCmd.TriggerAnim(centrifuge.Owner.Creature, "Cast", centrifuge.Owner.Character.CastAnimDelay);

        for (int i = 0; i < centrifuge.DynamicVars.Repeat.IntValue && i <orbSize; ++i)
        {
            OrbModel orbToReplace = centrifuge.Owner.PlayerCombatState.OrbQueue.Orbs[orbSize - (1 + i)];
            await OrbCmd.Replace(orbToReplace, ModelDb.GetById<OrbModel>(centrifuge.Owner.RunState.Rng.CombatOrbGeneration.NextItem<ModelId>((IEnumerable<ModelId>)experimentalOrbs)).ToMutable(), centrifuge.Owner);
        }
           
    }
    
    protected override void OnUpgrade() => this.DynamicVars.Repeat.UpgradeValueBy(1M);
}