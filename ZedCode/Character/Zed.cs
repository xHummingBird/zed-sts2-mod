using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Cards;
using Zed.ZedCode.Cards.Basic;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Character;

public class Zed : PlaceholderCharacterModel
{
    public const string CharacterId = "Zed";

    public static readonly Color Color = new("ffffff");

    private Vector2? _originalPosition;

    public override Color NameColor => Color;

    public override CharacterGender Gender =>
        CharacterGender.Masculine;

    public override int StartingHp => 40;

    public override IEnumerable<CardModel> StartingDeck =>
    [
        ModelDb.Card<StrikeZed>(),
        ModelDb.Card<StrikeZed>(),
        ModelDb.Card<StrikeZed>(),
        ModelDb.Card<StrikeZed>(),
        ModelDb.Card<StaticShock>(),
        ModelDb.Card<ThunderRush>(),
        ModelDb.Card<DefendZed>(),
        ModelDb.Card<DefendZed>(),
        ModelDb.Card<DefendZed>(),
        ModelDb.Card<DefendZed>(),
    ];

    public override IReadOnlyList<RelicModel> StartingRelics =>
    [
        ModelDb.Relic<ZedsKnuckle>()
    ];

    public override CardPoolModel CardPool =>
        ModelDb.CardPool<ZedCardPool>();

    public override RelicPoolModel RelicPool =>
        ModelDb.RelicPool<ZedRelicPool>();

    public override PotionPoolModel PotionPool =>
        ModelDb.PotionPool<ZedPotionPool>();

    // =========================================================================
    // CHARACTER UI
    // =========================================================================

    public override Control CustomIcon
    {
        get
        {
            var icon =
                NodeFactory<Control>.CreateFromResource(
                    CustomIconTexturePath);

            icon.SetAnchorsAndOffsetsPreset(
                Control.LayoutPreset.FullRect);

            return icon;
        }
    }

    public override CustomEnergyCounter? CustomEnergyCounter =>
        new(
            EnergyCounterPaths,
            new Color(0.2f, 0.2f, 0.2f),
            Colors.White
        );

    private string EnergyCounterPaths(int i)
    {
        string path =
            i switch
            {
                1 => "res://Zed/images/charui/big_energy.png",
                _ => "res://Zed/images/charui/blank.png"
            };

        GD.Print(
            $"[Zed Energy] Index: {i}, " +
            $"Path: {path}, " +
            $"Exists: {ResourceLoader.Exists(path)}"
        );

        return path;
    }

    public override string CustomIconTexturePath =>
        "character_icon_zed.png".CharacterUiPath();

    public override string CustomCharacterSelectIconPath =>
        "char_select_zed.png".CharacterUiPath();

    public override string CustomCharacterSelectLockedIconPath =>
        "char_select_char_name_locked.png".CharacterUiPath();

    public override string CustomMapMarkerPath =>
        "map_marker_zed.png".CharacterUiPath();

    private const string CustomVisualScenePath =
        "res://Zed/scenes/zed.tscn";
    
    public override string? CustomArmPointingTexturePath => "zed_hand_point.png".CharacterUiPath();
    public override string? CustomArmRockTexturePath => "zed_hand_rock.png".CharacterUiPath();
    public override string? CustomArmPaperTexturePath => "zed_hand_paper.png".CharacterUiPath();
    public override string? CustomArmScissorsTexturePath => "zed_hand_scissor.png".CharacterUiPath();
    
    public override string CustomRestSiteAnimPath => "res://Zed/scenes/zed_rest_site.tscn";

    public override string CustomMerchantAnimPath => "res://Zed/scenes/zed_merchant.tscn";

    public override string CustomCharacterSelectBg =>
        "res://Zed/images/charui/char_selection_bg_zed.tscn";

    public override string CharacterSelectSfx =>
        "res://Zed/sounds/run_start.wav";

    public override NCreatureVisuals? CreateCustomVisuals()
    {
        ZedAssets.EnsurePreloaded();

        return NodeFactory<NCreatureVisuals>.CreateFromScene(
            CustomVisualScenePath);
    }

    // =========================================================================
    // FORM MANAGEMENT
    // =========================================================================

    /// <summary>
    /// Determines Zed's current form using Zed's Heart.
    ///
    /// Level 0-9: _normal
    /// Level 10:  _sr
    ///
    /// All animations use the current form suffix.
    /// </summary>
    public string GetAnimationFormSuffix(
        Creature creature)
    {
        ZedsHeart? heart =
            creature.Player?.GetRelic<ZedsHeart>();

        return heart?.IsTransformed == true
            ? "_sr"
            : "_normal";
    }

    /// <summary>
    /// Converts a generic animation trigger into the animation
    /// belonging to Zed's current form.
    ///
    /// Unlike Ichigo, no animations are excluded from form suffixes.
    /// </summary>
    public string GetFormAnimationName(
        Creature creature,
        string trigger)
    {
        string baseAnimation =
            trigger.ToLowerInvariant() switch
            {
                "hit" => "hurt",
                "hurt" => "hurt",
                "idle" or "idle_loop" => "idle",
                "attack" => "attack",
                "block" => "block",
                "dash" => "dash",
                "retreat" => "retreat",
                "victory_before" => "victory_before",
                "victory" => "victory",
                "dead" => "die",
                "die" => "die",
                _ => trigger
            };

        string suffix =
            GetAnimationFormSuffix(creature);

        return $"{baseAnimation}{suffix}";
    }

    // =========================================================================
    // ANIMATION
    // =========================================================================

    public (
        float total,
        float[] impacts
    ) PlayAnimation(
        Creature creature,
        string trigger)
    {
        if (creature == null ||
            string.IsNullOrEmpty(trigger))
        {
            return (
                0f,
                Array.Empty<float>()
            );
        }

        var node =
            NCombatRoom.Instance?
                .GetCreatureNode(creature);

        if (node?.Visuals == null)
        {
            return (
                0f,
                Array.Empty<float>()
            );
        }

        var animPlayer =
            node.Visuals.GetNodeOrNull<AnimationPlayer>(
                "AnimationPlayer");

        if (animPlayer == null)
        {
            return (
                0f,
                Array.Empty<float>()
            );
        }

        string animationName =
            GetFormAnimationName(
                creature,
                trigger);

        if (!animPlayer.HasAnimation(animationName))
        {
            return (
                0f,
                Array.Empty<float>()
            );
        }

        var animation =
            animPlayer.GetAnimation(animationName);

        animPlayer.SpeedScale = 1f;
        animPlayer.Play(animationName);

        /*
         * Queue the idle animation belonging to the same form.
         *
         * Death and victory animations are excluded from automatic
         * idle queuing so they can finish normally.
         */
        string idleAnimation =
            GetFormAnimationName(
                creature,
                "idle");

        bool shouldQueueIdle =
            animationName != idleAnimation &&
            !animationName.StartsWith("die_") &&
            !animationName.StartsWith("victory_");

        if (shouldQueueIdle &&
            animPlayer.HasAnimation(idleAnimation))
        {
            animPlayer.Queue(idleAnimation);
        }

        return (
            (float)animation.Length,
            Array.Empty<float>()
        );
    }

    // =========================================================================
    // DELAYS
    // =========================================================================

    public Task Delay(
        Creature creature,
        float seconds)
    {
        if (seconds <= 0f)
            return Task.CompletedTask;

        int milliseconds =
            Math.Max(
                1,
                (int)Math.Round(
                    seconds * 1000f));

        return Task.Delay(milliseconds);
    }

    public Task DelayMs(
        Creature creature,
        int milliseconds)
    {
        if (milliseconds <= 0)
            return Task.CompletedTask;

        return Task.Delay(milliseconds);
    }

    // =========================================================================
    // DASH TO
    // =========================================================================

    public async Task DashTo(
        Creature player,
        Creature target,
        float durationSeconds = 0.3f,
        float distance = 200f,
        bool dashBehind = false,
        string? overrideAnim = "dash")
    {
        var node =
            NCombatRoom.Instance?
                .GetCreatureNode(player);

        var targetNode =
            NCombatRoom.Instance?
                .GetCreatureNode(target);

        if (node == null ||
            targetNode == null)
        {
            return;
        }

        if (!_originalPosition.HasValue)
            _originalPosition = node.Position;

        if (!string.IsNullOrEmpty(overrideAnim))
        {
            PlayAnimation(
                player,
                overrideAnim);
        }

        bool playerIsLeftOfTarget =
            node.Position.X <
            targetNode.Position.X;

        Vector2 offsetDirection =
            playerIsLeftOfTarget
                ? Vector2.Left
                : Vector2.Right;

        if (dashBehind)
            offsetDirection = -offsetDirection;

        Vector2 targetPosition =
            targetNode.Position +
            offsetDirection * distance;

        if (durationSeconds <= 0f)
        {
            node.Position = targetPosition;
            return;
        }

        var tween = node.CreateTween();

        tween.TweenProperty(
                node,
                "position",
                targetPosition,
                durationSeconds)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);

        await node.ToSignal(
            tween,
            Tween.SignalName.Finished);
    }

    // =========================================================================
    // DASH PAST
    // =========================================================================

    public async Task DashPast(
        Creature player,
        Creature target,
        string? attackAnim = null,
        float durationSeconds = 0.3f,
        float behindDistance = 200f,
        float overshoot = 0f)
    {
        var node =
            NCombatRoom.Instance?
                .GetCreatureNode(player);

        var targetNode =
            NCombatRoom.Instance?
                .GetCreatureNode(target);

        if (node == null ||
            targetNode == null)
        {
            return;
        }

        if (!_originalPosition.HasValue)
            _originalPosition = node.Position;

        Vector2 frontDirection =
            player.Side == CombatSide.Player
                ? Vector2.Left
                : Vector2.Right;

        Vector2 behindDirection =
            -frontDirection;

        Vector2 endPosition =
            targetNode.Position +
            behindDirection *
            (behindDistance + overshoot);

        if (!string.IsNullOrEmpty(attackAnim))
        {
            PlayAnimation(
                player,
                attackAnim);
        }

        if (durationSeconds <= 0f)
        {
            node.Position = endPosition;
            return;
        }

        var tween = node.CreateTween();

        tween.TweenProperty(
                node,
                "position",
                endPosition,
                durationSeconds)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);

        await node.ToSignal(
            tween,
            Tween.SignalName.Finished);
    }
    
    // =============================================================
// PROJECTILE
// =============================================================

    public async Task<Node2D?> PlayProjectile(
        Creature source,
        Creature target,
        string animationName,
        Vector2? spawnOffset = null,
        float stopDistance = 0f,
        float duration = 0.3f,
        bool faceTarget = false)
    {
        var sourceNode =
            NCombatRoom.Instance?
                .GetCreatureNode(source);

        var targetNode =
            NCombatRoom.Instance?
                .GetCreatureNode(target);

        if (sourceNode == null ||
            targetNode == null)
            return null;

        var scene =
            GD.Load<PackedScene>(
                "res://Zed/scenes/vfx.tscn");

        if (scene == null)
            return null;

        var projectile =
            scene.Instantiate<Node2D>();

        NCombatRoom.Instance!.AddChild(projectile);

        Vector2 startPos =
            sourceNode.GlobalPosition +
            (spawnOffset ?? Vector2.Zero);

        Vector2 targetPos =
            targetNode.GlobalPosition;

        Vector2 direction =
            (targetPos - startPos).Normalized();

        Vector2 endPos =
            targetPos - direction * stopDistance;

        projectile.GlobalPosition = startPos;

        if (faceTarget)
            projectile.GlobalRotation = direction.Angle();

        var animPlayer =
            projectile.GetNodeOrNull<AnimationPlayer>(
                "AnimationPlayer");

        if (animPlayer != null &&
            animPlayer.HasAnimation(animationName))
        {
            animPlayer.Play(animationName);
        }

        var tween = projectile.CreateTween();

        tween.TweenProperty(
                projectile,
                "global_position",
                endPos,
                duration)
            .SetTrans(Tween.TransitionType.Quad)
            .SetEase(Tween.EaseType.Out);

        await projectile.ToSignal(
            tween,
            Tween.SignalName.Finished);

        return projectile;
    }

    // =========================================================================
    // RETREAT
    // =========================================================================

    public async Task Retreat(
        Creature player,
        string? animation = "retreat",
        bool goIdle = true,
        float duration = 0.3f)
    {
        var node =
            NCombatRoom.Instance?
                .GetCreatureNode(player);

        if (node == null ||
            !_originalPosition.HasValue)
        {
            return;
        }

        if (!string.IsNullOrEmpty(animation))
        {
            PlayAnimation(
                player,
                animation);
        }

        if (duration <= 0f)
        {
            node.Position =
                _originalPosition.Value;
        }
        else
        {
            var tween = node.CreateTween();

            tween.TweenProperty(
                    node,
                    "position",
                    _originalPosition.Value,
                    duration)
                .SetTrans(Tween.TransitionType.Quad)
                .SetEase(Tween.EaseType.InOut);

            await node.ToSignal(
                tween,
                Tween.SignalName.Finished);
        }

        _originalPosition = null;

        if (node.Visuals != null)
            node.Visuals.Position = Vector2.Zero;

        if (goIdle)
        {
            PlayAnimation(
                player,
                "idle");
        }
    }

    // =========================================================================
    // ORIGINAL POSITION MANAGEMENT
    // =========================================================================

    public void RememberCombatPosition(
        Creature creature)
    {
        var node =
            NCombatRoom.Instance?
                .GetCreatureNode(creature);

        if (node == null)
            return;

        if (!_originalPosition.HasValue)
            _originalPosition = node.Position;
    }

    public void ForgetCombatPosition()
    {
        _originalPosition = null;
    }

    public Vector2? GetOriginalCombatPosition()
    {
        return _originalPosition;
    }

    // =========================================================================
    // SCREEN SHAKE
    // =========================================================================

    public void DoScreenShake(
        ShakeStrength strength =
            ShakeStrength.Medium,
        ShakeDuration duration =
            ShakeDuration.Short)
    {
        NGame.Instance?.ScreenShake(
            strength,
            duration);
    }

    // =========================================================================
    // VFX
    // =========================================================================

    public Node2D? PlayVfxOnTarget(
        Creature target,
        string path,
        string animName)
    {
        var targetNode =
            NCombatRoom.Instance?
                .GetCreatureNode(target);

        if (targetNode?.Visuals == null)
            return null;

        var scene =
            GD.Load<PackedScene>(path);

        if (scene == null)
            return null;

        var vfx =
            scene.Instantiate<Node2D>();

        targetNode.Visuals.AddChild(vfx);
        vfx.Position = Vector2.Zero;

        var animPlayer =
            vfx.GetNodeOrNull<AnimationPlayer>(
                "AnimationPlayer");

        if (animPlayer != null &&
            animPlayer.HasAnimation(animName))
        {
            animPlayer.SpeedScale = 1f;
            animPlayer.Play(animName);
        }

        return vfx;
    }

    public Control PlayCutIn(
        string animName)
    {
        var scene =
            GD.Load<PackedScene>(
                "res://Zed/scenes/cutin.tscn");

        var cutIn =
            scene.Instantiate<Control>();

        NGame.Instance.AddChild(cutIn);

        var visualAnchor =
            cutIn.GetNode<Node2D>("Visuals");

        var viewportSize =
            cutIn.GetViewportRect().Size;

        visualAnchor.Position =
            viewportSize / 2f;

        var animPlayer =
            cutIn.GetNode<AnimationPlayer>(
                "AnimationPlayer");

        if (animPlayer.HasAnimation(animName))
            animPlayer.Play(animName);

        return cutIn;
    }

    // =========================================================================
    // AUTOMATIC ANIMATION TRIGGERS
    // =========================================================================

    [HarmonyPatch(
        typeof(NCreature),
        nameof(NCreature.SetAnimationTrigger))]
    public static class NCreatureSetTriggerPatch
    {
        [HarmonyPrefix]
        public static bool Prefix(
            NCreature __instance,
            string trigger)
        {
            if (__instance.Entity?
                    .Player?
                    .Character is Zed character)
            {
                character.PlayAnimation(
                    __instance.Entity,
                    trigger);

                return false;
            }

            return true;
        }
    }

    // =========================================================================
    // DEATH ANIMATION
    // =========================================================================

    [HarmonyPatch(
        typeof(NCreature),
        nameof(NCreature.StartDeathAnim))]
    public static class ZedStartDeathAnimPatch
    {
        [HarmonyPostfix]
        public static void Postfix(
            NCreature __instance,
            ref float __result)
        {
            if (__instance.Entity?
                    .Player?
                    .Character is not Zed character)
            {
                return;
            }

            AudioHelper.PlayRandomGameover();
            BattleTheme.Stop();

            var animation =
                character.PlayAnimation(
                    __instance.Entity,
                    "die");

            __result =
                animation.total > 0f
                    ? animation.total
                    : 1.5f;
        }
    }

    // =========================================================================
    // VICTORY ANIMATION
    // =========================================================================

    [HarmonyPatch(
        typeof(Hook),
        nameof(Hook.AfterCombatVictory))]
    public static class ZedVictoryAnimationPatch
    {
        [HarmonyPostfix]
        public static void Postfix(
            IRunState runState,
            CombatState? combatState)
        {
            var creatures =
                combatState?
                    .Creatures?
                    .Where(creature =>
                        creature.IsPlayer);

            if (creatures == null)
                return;

            foreach (var creature in creatures)
            {
                if (creature.Player?.Character
                    is not Zed character)
                {
                    continue;
                }

                var node =
                    NCombatRoom.Instance?
                        .GetCreatureNode(creature);

                var animPlayer =
                    node?
                        .Visuals?
                        .GetNodeOrNull<AnimationPlayer>(
                            "AnimationPlayer");

                if (animPlayer == null)
                    continue;

                animPlayer.SpeedScale = 1f;

                AudioHelper.PlayRandomVictory();

                string victoryBefore =
                    character.GetFormAnimationName(
                        creature,
                        "victory_before");

                string victory =
                    character.GetFormAnimationName(
                        creature,
                        "victory");

                if (animPlayer.HasAnimation(
                    victoryBefore))
                {
                    animPlayer.Play(
                        victoryBefore);

                    if (animPlayer.HasAnimation(
                        victory))
                    {
                        animPlayer.Queue(
                            victory);
                    }
                }
                else if (animPlayer.HasAnimation(
                    victory))
                {
                    animPlayer.Play(
                        victory);
                }
            }
        }
    }

    // =========================================================================
    // DAMAGE ANIMATION
    // =========================================================================

    [HarmonyPatch(
        typeof(Hook),
        nameof(Hook.AfterDamageReceived))]
    public static class ZedDamageAnimationPatch
    {
        [HarmonyPostfix]
        public static void Postfix(
            Creature target,
            DamageResult result,
            ValueProp props,
            Creature? dealer)
        {
            if (target.Player?.Character
                is not Zed character)
            {
                return;
            }

            if (dealer == null ||
                dealer.Side != CombatSide.Enemy)
            {
                return;
            }

            if (props.HasFlag(
                    ValueProp.SkipHurtAnim) ||
                props.HasFlag(
                    ValueProp.Unpowered))
            {
                return;
            }

            if (result.WasFullyBlocked &&
                result.BlockedDamage > 0)
            {
                character.PlayAnimation(
                    target,
                    "block");
                
            }
            
            else
            {
                character.PlayAnimation(
                    target,
                    "hit");
                AudioHelper.PlayRandomDamaged();
            }
        }
    }
}