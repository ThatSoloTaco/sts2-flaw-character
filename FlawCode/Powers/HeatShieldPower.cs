using BaseLib.Abstracts;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace Flaw.FlawCode.Powers;

public class HeatShieldPower: CustomPowerModel
{
    protected override HashSet<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromCard<Burn>()];

    public override async Task<Task> AfterCardEnteredCombat(CardModel card)
    {
        if (card.Title.Equals(ModelDb.Card<Burn>().Title))
        {
            card.RemoveFromState();
            await PowerCmd.TickDownDuration((PowerModel)this);
        }
            

        return Task.CompletedTask;
    }
    
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
}