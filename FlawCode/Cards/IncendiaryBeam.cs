using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using Flaw.FlawCode.Orbs;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Orbs;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;
using Logger = MegaCrit.Sts2.Core.Logging.Logger;

namespace Flaw.FlawCode.Cards;



[Pool(typeof(FlawCardPool))]
public class IncendiaryBeam(): CustomCardModel(2, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.None];

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[4]
    {
        new DynamicVar("Deplete", 0M).WithTooltip(),
        (DynamicVar)new CalculationBaseVar(0M),
        (DynamicVar)new ExtraDamageVar(10M),
        (DynamicVar)new CalculatedDamageVar(ValueProp.Move).WithMultiplier(
            ((Func<CardModel, Creature, Decimal>)((card, _) =>
            {
                if (card.Owner.PlayerCombatState != null)
                    return card.Owner.PlayerCombatState.OrbQueue.Orbs
                        .Where<OrbModel>((Func<OrbModel, bool>)(orb => orb is MoltenOrb)).Count();
                return new Decimal(0);
            }))!)

    };
    
    protected override HashSet<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromOrb<MoltenOrb>()];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Entities.Cards.CardPlay play)
    {
        IncendiaryBeam incendiaryBeam = this;
        decimal finalDamageInt = incendiaryBeam.DynamicVars.CalculatedDamage.PreviewValue;
      
        ArgumentNullException.ThrowIfNull((object) incendiaryBeam.Owner.PlayerCombatState!, "incendiaryBeam.Owner.PlayerCombatState");
        List<OrbModel> otherOrbs = incendiaryBeam.Owner.PlayerCombatState.OrbQueue.Orbs.Where<OrbModel>(
            (Func<OrbModel, bool>)(orb => !(orb is MoltenOrb))).ToList();

        int orbCapacity = incendiaryBeam.Owner.PlayerCombatState.OrbQueue.Capacity;
        OrbCmd.RemoveSlots(incendiaryBeam.Owner, orbCapacity);
        await OrbCmd.AddSlots(incendiaryBeam.Owner, orbCapacity);

        foreach (OrbModel orb in otherOrbs)
        {
            Log.Info(orb.Title.ToString() + " " + otherOrbs.Count());
            await OrbCmd.Channel(choiceContext, orb, incendiaryBeam.Owner); 
        }

        ArgumentNullException.ThrowIfNull((object) play.Target!, "play.Target");
        AttackCommand attackCommand = await DamageCmd.Attack(finalDamageInt).FromCard((CardModel) incendiaryBeam).Targeting(play.Target).WithHitFx("vfx/vfx_attack_blunt", tmpSfx: "blunt_attack.mp3").Execute(choiceContext);

    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}