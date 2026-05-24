using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Flaw.FlawCode.Character;
using Flaw.FlawCode.Orbs;
using Flaw.FlawCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.MonsterMoves.Intents;
using MegaCrit.Sts2.Core.ValueProps;

namespace Flaw.FlawCode.Cards;


[Pool(typeof(FlawCardPool))]

  public class SelfDestruct() : CustomCardModel(3, CardType.Attack, CardRarity.Rare, TargetType.AllEnemies)
  {
      protected override HashSet<CardTag> CanonicalTags => [CardTag.None];
      public override HashSet<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
      
      protected override IEnumerable<DynamicVar> CanonicalVars => [ 
          new DynamicVar("PreserveHP", 5M),
          new DynamicVar("Burning", 0M).WithTooltip(),
          (DynamicVar) new CalculationBaseVar(0M),
          (DynamicVar) new ExtraDamageVar(1M),
          (DynamicVar) new CalculatedDamageVar(ValueProp.Move).WithMultiplier(((Func<CardModel, Creature, Decimal>) ((card, _) => (Decimal) card.Owner.Creature.CurrentHp - (int)(card.Owner.Creature.MaxHp * (card.IsUpgraded ? 0.1 : 0.05))))!)
          
      ];
      protected override async Task OnPlay(MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
          MegaCrit.Sts2.Core.Entities.Cards.CardPlay play)
      {
          SelfDestruct selfDestruct = this;
          
          IEnumerable<DamageResult> damageResults = await CreatureCmd.Damage(choiceContext, selfDestruct.Owner.Creature, selfDestruct.DynamicVars.CalculatedDamage.PreviewValue, ValueProp.Unblockable | ValueProp.Unpowered | ValueProp.Move, (CardModel) selfDestruct);
          AttackCommand attackCommand = await DamageCmd.Attack(selfDestruct.DynamicVars.CalculatedDamage.PreviewValue).FromCard((CardModel) selfDestruct).TargetingAllOpponents(selfDestruct.CombatState!).WithHitFx("vfx/vfx_fire_burning").SpawningHitVfxOnEachCreature().Execute(choiceContext);
          List<CardModel> list1 = PileType.Hand.GetPile(selfDestruct.Owner).Cards.ToList<CardModel>();
          int exhaustCount = list1.Count;
          foreach (CardModel card in list1)
              await CardCmd.Exhaust(choiceContext, card);
          BurningPower burningPower = (await PowerCmd.Apply<BurningPower>(selfDestruct.Owner.Creature, 1, selfDestruct.Owner.Creature, (CardModel) selfDestruct))!;

          PlayerCmd.EndTurn(selfDestruct.Owner, false);
      }

      protected override void OnUpgrade()
      {
          DynamicVars["PreserveHP"].UpgradeValueBy(5M);
      }
  }