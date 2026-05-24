using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;

namespace Flaw.FlawCode.Powers;

public class DarkEnergyPower: CustomPowerModel
{
    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if (player.MaxEnergy - Amount <= 0)
        {
            PlayerCmd.LoseEnergy(player.MaxEnergy, player);
        }
        else
        {
            PlayerCmd.LoseEnergy((Decimal)((Amount)), player);
        }

        PowerCmd.Apply<PlasmaticGooPower>(player.Creature, 1M, player.Creature, null as CardModel);
        

        PowerCmd.TickDownDuration((PowerModel) this);
        return Task.CompletedTask;
    }

    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;
}