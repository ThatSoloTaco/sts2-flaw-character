using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Flaw.FlawCode.Powers;

public class BurningPower: CustomPowerModel
{
    public override async Task AfterSideTurnStart(CombatSide side, CombatState combatState)
    {
        BurningPower burningPower = this;
        if (side != burningPower.Owner.Side)
            return;
        burningPower.Flash();
        if (burningPower.Owner.Player != null)
        {
            int orbCapacity = burningPower.Owner.Player.PlayerCombatState!.OrbQueue.Capacity;
            for(int i = 0; i < orbCapacity; i++) 
                CardCmd.PreviewCardPileAdd(await CardPileCmd.AddGeneratedCardToCombat((CardModel) burningPower.CombatState.CreateCard<Burn>(burningPower.Owner.Player), PileType.Draw, true));
        }

        // FocusPower focusPower = await PowerCmd.Apply<FocusPower>(biasedCognitionPower.Owner, (Decimal) -biasedCognitionPower.Amount, biasedCognitionPower.Owner, (CardModel) null);
    }

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
}