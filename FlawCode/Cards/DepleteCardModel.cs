using BaseLib.Abstracts;
using BaseLib.Patches.Content;
using Flaw.FlawCode.Orbs;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;

namespace Flaw.FlawCode.Cards;

public abstract class DepleteCardModel : CustomCardModel
{
    public DepleteCardModel(int baseCost, CardType type, CardRarity rarity, TargetType target, bool showInCardLibrary = true, bool autoAdd = true) : base(baseCost, type, rarity, target, showInCardLibrary, autoAdd)
    {
        if (!autoAdd)
            return;
        CustomContentDictionary.AddModel(this.GetType());
    }

    public async Task<int> Deplete<T>(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext, int amount = -1)
    {
        ArgumentNullException.ThrowIfNull((object) Owner.PlayerCombatState!, "incendiaryBeam.Owner.PlayerCombatState");
        List<OrbModel> otherOrbs = Owner.PlayerCombatState.OrbQueue.Orbs
            .Where<OrbModel>(
            (Func<OrbModel, bool>)(orb => !(orb is T))).ToList();

        int orbCapacity = Owner.PlayerCombatState.OrbQueue.Capacity;
        OrbCmd.RemoveSlots(Owner, orbCapacity);
        await OrbCmd.AddSlots(Owner, orbCapacity);

        foreach (OrbModel orb in otherOrbs)
        {
            await OrbCmd.Channel(choiceContext, orb, Owner); 
        }

        return 0;
    }
}