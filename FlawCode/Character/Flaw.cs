using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Flaw.FlawCode.Cards;
using Flaw.FlawCode.Extensions;
using Flaw.FlawCode.Orbs;
using Flaw.FlawCode.Relics;
using Godot;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Relics;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace Flaw.FlawCode.Character;

public class Flaw : PlaceholderCharacterModel
{
    public const string CharacterId = "Flaw";

    public static readonly Color Color = StsColors.aqua;
    public override string PlaceholderID => "defect";

    public override int BaseOrbSlotCount => 2;


    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Neutral;
    public override int StartingHp => 70;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeFlaw>(),
        ModelDb.Card<StrikeFlaw>(),
        ModelDb.Card<StrikeFlaw>(),
        ModelDb.Card<StrikeFlaw>(),
        ModelDb.Card<DefendFlaw>(),
        ModelDb.Card<DefendFlaw>(),
        ModelDb.Card<DefendFlaw>(),
        ModelDb.Card<DefendFlaw>(),
        ModelDb.Card<Warp>(),
        ModelDb.Card<BatteryLeak>()
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<MeltingCell>()
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<FlawCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<FlawRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<FlawPotionPool>();
}