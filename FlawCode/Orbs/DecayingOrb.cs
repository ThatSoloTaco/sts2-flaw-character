using System.Collections;
using System.Collections.ObjectModel;
using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;

namespace Flaw.FlawCode.Orbs;

public class DecayingOrb: CustomOrbModel
{
    public override bool IncludeInRandomPool => false;
    
    public override Color DarkenedColor => new Color("00D652");
    public override string? CustomIconPath => "res://Flaw/images/orbs/burning_orb.png";
    
    public override string? CustomPassiveSfx => "event:/sfx/characters/defect/defect_dark_passive";
    public override string? CustomEvokeSfx => "event:/sfx/characters/defect/defect_dark_evoke";
    public override string? CustomChannelSfx => "event:/sfx/characters/defect/defect_dark_channel";
    
    public override Decimal PassiveVal => 1M;

    public override Decimal EvokeVal => 1M;
    
    public override Node2D? CreateCustomSprite()
    {
        var container = new Node2D();
        // back layer: dark orb (green tint)
        string darkPath = SceneHelper.GetScenePath("orbs/orb_visuals/plasma_orb");
        Node2D dark = PreloadManager.Cache.GetScene(darkPath)
            .Instantiate<Node2D>(PackedScene.GenEditState.Disabled);
        new MegaSprite(dark.GetNode("SpineSkeleton"))
            .GetAnimationState().SetAnimation("idle_loop");
        dark.Modulate = new Color(0f, 0.8f, 0.3f, 1.0f);
        dark.Scale = new Vector2(1.1f, 1.1f);
        container.AddChild(dark);
        // front layer: glass orb (bright green core)
        string glassPath = SceneHelper.GetScenePath("orbs/orb_visuals/plasma_orb");
        Node2D glass = PreloadManager.Cache.GetScene(glassPath)
            .Instantiate<Node2D>(PackedScene.GenEditState.Disabled);
        new MegaSprite(glass.GetNode("SpineSkeleton"))
            .GetAnimationState().SetAnimation("idle_loop");
        glass.Modulate = new Color(0f, 1f, 0.5f, 1.0f);
        container.AddChild(glass);
        return container;
    }
    
    
    
    public override Decimal ModifyHandDraw(Player player, Decimal count)
    {
        return player != Owner ? count : Math.Max(0M, count - 1);
    }



    
    public override async Task Passive(PlayerChoiceContext choiceContext, Creature? target)
    {
        
    }
    
    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext playerChoiceContext)
    {
        await Cmd.Wait(0.25f);
        await CardPileCmd.ShuffleIfNecessary(playerChoiceContext, Owner);
        CardPile drawPile = PileType.Draw.GetPile(Owner);
        CardModel cardModel = drawPile.Cards.FirstOrDefault<CardModel>();
        await Cmd.Wait(0.5f);
        await CardCmd.Exhaust(playerChoiceContext, cardModel);

        return [Owner.Creature];

    }
}