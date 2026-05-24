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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Flaw.FlawCode.Cards;

[Pool(typeof(FlawCardPool))]
public class OrbcellerationCannon(): CustomCardModel(2, CardType.Attack, CardRarity.Ancient, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.None];

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[5]
    {
        new RepeatVar(1),
        new DynamicVar("Deplete", 0M).WithTooltip(),
        (DynamicVar)new CalculationBaseVar(0M),
        (DynamicVar)new ExtraDamageVar(10M),
        (DynamicVar)new CalculatedDamageVar(ValueProp.Move).WithMultiplier(
            ((Func<CardModel, Creature, Decimal>)((card, _) =>
            {
                if (card.Owner.PlayerCombatState != null)
                    return card.Owner.PlayerCombatState.OrbQueue.Orbs.Count();
                return new Decimal(0);
            }))!)

    };
    
    protected override HashSet<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromOrb<DecayingOrb>(), 
        HoverTipFactory.FromPower<PoisonPower>()];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Entities.Cards.CardPlay play)
    {
        decimal finalDamageInt = DynamicVars.CalculatedDamage.PreviewValue;

        ArgumentNullException.ThrowIfNull((object) Owner.PlayerCombatState!, "incendiaryBeam.Owner.PlayerCombatState");
        List<OrbModel> otherOrbs = Owner.PlayerCombatState.OrbQueue.Orbs.ToList();
       
  
        for (int i = 0; i < otherOrbs.Count(); ++i)
            await OrbCmd.EvokeNext(choiceContext, Owner);

        for (int i = 0; i < DynamicVars.Repeat.IntValue; ++i)
        {
            foreach (OrbModel orb in otherOrbs)
            {
                await OrbCmd.Channel(choiceContext, orb, Owner);
                await Cmd.Wait(0.25f);
            }
        }

        ArgumentNullException.ThrowIfNull((object) play.Target!, "play.Target");
        AttackCommand attackCommand = await DamageCmd.Attack(finalDamageInt).FromCard((CardModel) this).Targeting(play.Target).WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3").Execute(choiceContext);
    }

    protected override void OnUpgrade() => DynamicVars.Repeat.UpgradeValueBy(1M);
}