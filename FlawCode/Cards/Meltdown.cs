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
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Flaw.FlawCode.Cards;

[Pool(typeof(FlawCardPool))]
public class Meltdown(): CustomCardModel(2, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.None];

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[4]
    {
        new DynamicVar("Deplete", 0M).WithTooltip(),
        (DynamicVar)new CalculationBaseVar(0M),
        (DynamicVar)new CalculationExtraVar(3M),
        (DynamicVar)new CalculatedVar("DecayPoison").WithMultiplier(
            ((Func<CardModel, Creature, Decimal>)((card, _) =>
            {
                if (card.Owner.PlayerCombatState != null)
                    return card.Owner.PlayerCombatState.OrbQueue.Orbs
                        .Where<OrbModel>((Func<OrbModel, bool>)(orb => orb is DecayingOrb)).Count();
                return new Decimal(0);
            }))!)

    };
    
    protected override HashSet<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromOrb<DecayingOrb>(), 
        HoverTipFactory.FromPower<PoisonPower>()];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Entities.Cards.CardPlay play)
    {
        ArgumentNullException.ThrowIfNull((object) Owner.PlayerCombatState!, "incendiaryBeam.Owner.PlayerCombatState");
        List<OrbModel> otherOrbs = Owner.PlayerCombatState.OrbQueue.Orbs.Where<OrbModel>(
            (Func<OrbModel, bool>)(orb => !(orb is DecayingOrb))).ToList();

        int orbCapacity = Owner.PlayerCombatState.OrbQueue.Capacity;
        OrbCmd.RemoveSlots(Owner, orbCapacity);
        await OrbCmd.AddSlots(Owner, orbCapacity);

        foreach (OrbModel orb in otherOrbs)
        {
            await OrbCmd.Channel(choiceContext, orb, Owner); 
            await Cmd.Wait(0.25f);
        }

        ArgumentNullException.ThrowIfNull((object) play.Target!, "play.Target");
        Log.Info("HELP " + DynamicVars["DecayPoison"].IntValue);
        PoisonPower poisonPower = await PowerCmd.Apply<PoisonPower>(play.Target, DynamicVars["DecayPoison"].PreviewValue, Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}