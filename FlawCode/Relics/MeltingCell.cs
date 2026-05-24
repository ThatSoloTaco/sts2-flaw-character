using BaseLib.Abstracts;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using Flaw.FlawCode.Orbs;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Orbs;

namespace Flaw.FlawCode.Relics;

[Pool(typeof(FlawRelicPool))]
public class MeltingCell: CustomRelicModel
{
    private const string _decaryingKey = "Decaying";

    public override RelicRarity Rarity => RelicRarity.Starter;
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar("Decaying", 1M)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        ..new IHoverTip[2]{
            HoverTipFactory.Static(StaticHoverTip.Channeling),
            HoverTipFactory.FromOrb<DecayingOrb>()
        }];

    public override async Task BeforeSideTurnStart(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        CombatState combatState)
    {
        MeltingCell meltingCell = this;
        if (side != meltingCell.Owner.Creature.Side || combatState.RoundNumber > 1)
            return;
        for (int i = 0; (Decimal) i < meltingCell.DynamicVars["Decaying"].BaseValue; ++i)
            await OrbCmd.Channel<DecayingOrb>(choiceContext, meltingCell.Owner);
    }
    
    public override RelicModel GetUpgradeReplacement()
    {
        return ModelDb.Relic<StabilizingCell>();
    }
}