using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using Flaw.FlawCode.Orbs;
using Flaw.FlawCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Flaw.FlawCode.Cards;

[Pool(typeof(FlawCardPool))]
public class ParadoxicalEvent(): CustomCardModel(0, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
{
    protected override bool HasEnergyCostX => true;

    protected override HashSet<CardTag> CanonicalTags => [CardTag.None];

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[4]
    {
        new DynamicVar("Deplete", 0M).WithTooltip(),
        (DynamicVar)new CalculationBaseVar(0M),
        (DynamicVar)new CalculationExtraVar(1M),
        (DynamicVar)new CalculatedVar("DarkEnergyCounter").WithMultiplier(
            ((Func<CardModel, Creature, Decimal>)((card, _) =>
            {
                if (card.Owner.PlayerCombatState != null)
                    return card.Owner.PlayerCombatState.OrbQueue.Orbs
                        .Where<OrbModel>((Func<OrbModel, bool>)(orb => orb is WarpingOrb)).Count();
                return new Decimal(0);
            }))!)

    };
    
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];
    
    protected override HashSet<IHoverTip> ExtraHoverTips => [
        
        HoverTipFactory.FromOrb<WarpingOrb>(),
        HoverTipFactory.FromPower<HyperspacePower>(),
        HoverTipFactory.FromPower<DarkEnergyPower>(),
    ];

    protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, MegaCrit.Sts2.Core.Entities.Cards.CardPlay play)
    {
        ArgumentNullException.ThrowIfNull((object) Owner.PlayerCombatState!, "incendiaryBeam.Owner.PlayerCombatState");
        List<OrbModel> otherOrbs = Owner.PlayerCombatState.OrbQueue.Orbs.Where<OrbModel>(
            (Func<OrbModel, bool>)(orb => !(orb is WarpingOrb))).ToList();

        int orbCapacity = Owner.PlayerCombatState.OrbQueue.Capacity;
        OrbCmd.RemoveSlots(Owner, orbCapacity);
        await OrbCmd.AddSlots(Owner, orbCapacity);

        foreach (OrbModel orb in otherOrbs)
        {
            await OrbCmd.Channel(choiceContext, orb, Owner); 
            await Cmd.Wait(0.25f);
        }

        int hyperspacePowerAmt = ResolveEnergyXValue();
        if (IsUpgraded)
            hyperspacePowerAmt += 1;

        if (DynamicVars["DarkEnergyCounter"].PreviewValue > 0)
        {
            HyperspacePower hyerspacePower =
                await PowerCmd.Apply<HyperspacePower>(Owner.Creature, hyperspacePowerAmt, Owner.Creature, (CardModel)null);
            DarkEnergyPower darkEnergyPower = await PowerCmd.Apply<DarkEnergyPower>(Owner.Creature,
                DynamicVars["DarkEnergyCounter"].PreviewValue, Owner.Creature, (CardModel)null);
        }

    }
}