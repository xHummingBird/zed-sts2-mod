using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using Zed.ZedCode.Extensions;

namespace Zed.ZedCode.Mechanics.Overcharge;

public partial class ChargeDisplayOverlay : Control
{
    public static ChargeDisplayOverlay? Instance
    {
        get;
        private set;
    }

    private Control? _display;

    private TextureRect? _charge1;
    private TextureRect? _charge2;
    private TextureRect? _charge3;

    private AnimationPlayer? _anim;

    private Player? _player;
    private IHoverTip? _hoverTip;

    private int _lastProgress = -1;

    public override void _Ready()
    {
        Instance = this;
        Name = "ChargeDisplayOverlay";

        MouseFilter =
            MouseFilterEnum.Pass;

        CallDeferred(nameof(Setup));
    }

    private async void Setup()
    {
        if (!IsInsideTree())
            return;

        for (int i = 0; i < 60; i++)
        {
            var state =
                CombatManager.Instance?
                    .DebugOnlyGetState();

            Player? player =
                state?.Players.FirstOrDefault(
                    p => LocalContext.IsMe(p)
                );

            if (player != null)
            {
                if (player.Character is not Character.Zed)
                {
                    QueueFree();
                    return;
                }

                _player = player;
                break;
            }

            SceneTree? tree = GetTree();

            if (tree == null)
                return;

            await ToSignal(
                tree,
                SceneTree.SignalName.ProcessFrame
            );
        }

        if (_player == null)
        {
            QueueFree();
            return;
        }

        PackedScene? scene =
            GD.Load<PackedScene>(
                "res://Zed/scenes/charge_display.tscn"
            );

        if (scene == null)
        {
            GD.PushError(
                "[Zed Charge] Failed to load charge_display.tscn"
            );

            QueueFree();
            return;
        }

        _display =
            scene.Instantiate<Control>();

        AddChild(_display);

        _display.MouseFilter =
            MouseFilterEnum.Pass;

        _display.SetAnchorsPreset(
            LayoutPreset.BottomLeft
        );

        /*
         * Starting position.
         * Adjust after testing the vertical scene beside the energy UI.
         */
        _display.Position =
            new Vector2(35f, 50f);

        _charge1 =
            _display.GetNodeOrNull<TextureRect>(
                "charge1"
            );

        _charge2 =
            _display.GetNodeOrNull<TextureRect>(
                "charge2"
            );

        _charge3 =
            _display.GetNodeOrNull<TextureRect>(
                "charge3"
            );

        _anim =
            _display.GetNodeOrNull<AnimationPlayer>(
                "AnimationPlayer"
            );

        _anim?.Play("spin");

        _hoverTip =
            ZedStaticHoverTips.Charge;

        _display.Connect(
            SignalName.MouseEntered,
            Callable.From(OnHovered)
        );

        _display.Connect(
            SignalName.MouseExited,
            Callable.From(OnUnhovered)
        );

        SynchronizeDisplay();
    }

    public override void _Process(
        double delta)
    {
        UpdateDisplay();
    }

    private void SynchronizeDisplay()
    {
        if (_player == null)
            return;

        if (_charge1 == null ||
            _charge2 == null ||
            _charge3 == null)
        {
            return;
        }

        int progress = Math.Clamp(
            OverchargeHelper.GetOverchargeAmount(
                _player
            ),
            0,
            3
        );

        ResetCharge(
            _charge1,
            progress >= 1
        );

        ResetCharge(
            _charge2,
            progress >= 2
        );

        ResetCharge(
            _charge3,
            progress >= 3
        );

        _lastProgress = progress;
    }

    private static void ResetCharge(
        TextureRect charge,
        bool visible)
    {
        charge.Visible = visible;
        charge.Scale = Vector2.One;
        charge.Modulate = Colors.White;
    }

    private void PlayGainAnimation(
        TextureRect? charge)
    {
        if (charge == null)
            return;

        charge.Visible = true;
        charge.Modulate = Colors.White;
        charge.Scale =
            new Vector2(2f, 2f);

        Tween tween =
            charge.CreateTween();

        tween.TweenProperty(
                charge,
                "scale",
                Vector2.One,
                0.5f
            )
            .SetTrans(
                Tween.TransitionType.Back
            )
            .SetEase(
                Tween.EaseType.Out
            );
    }

    private void AnimateChargeConsume(
        TextureRect? charge)
    {
        if (charge == null)
            return;

        charge.Visible = true;
        charge.Scale = Vector2.One;
        charge.Modulate = Colors.White;

        Tween tween =
            charge.CreateTween();

        tween.Parallel()
            .TweenProperty(
                charge,
                "scale",
                new Vector2(2f, 2f),
                0.5f
            )
            .SetTrans(
                Tween.TransitionType.Back
            )
            .SetEase(
                Tween.EaseType.Out
            );

        tween.Parallel()
            .TweenProperty(
                charge,
                "modulate:a",
                0f,
                0.5f
            );

        tween.TweenCallback(
            Callable.From(() =>
            {
                if (!GodotObject
                        .IsInstanceValid(charge))
                {
                    return;
                }

                charge.Visible = false;
                charge.Scale = Vector2.One;
                charge.Modulate = Colors.White;
            })
        );
    }

    private void PlayGainAnimations(
        int previousProgress,
        int currentProgress)
    {
        /*
         * This also supports immediate Overcharge:
         * 0 -> 3 animates all three charges.
         */
        if (previousProgress < 1 &&
            currentProgress >= 1)
        {
            PlayGainAnimation(_charge1);
        }

        if (previousProgress < 2 &&
            currentProgress >= 2)
        {
            PlayGainAnimation(_charge2);
        }

        if (previousProgress < 3 &&
            currentProgress >= 3)
        {
            PlayGainAnimation(_charge3);
        }
    }

    private void PlayConsumeAnimations(
        int previousProgress,
        int currentProgress)
    {
        /*
         * Normal discharge:
         *
         * 3 -> 2 animates charge3
         * 2 -> 1 animates charge2
         * 1 -> 0 animates charge1
         *
         * This also supports clearing multiple charges at once.
         */
        if (previousProgress >= 3 &&
            currentProgress < 3)
        {
            AnimateChargeConsume(_charge3);
        }

        if (previousProgress >= 2 &&
            currentProgress < 2)
        {
            AnimateChargeConsume(_charge2);
        }

        if (previousProgress >= 1 &&
            currentProgress < 1)
        {
            AnimateChargeConsume(_charge1);
        }
    }

    private void UpdateDisplay()
    {
        if (_player == null)
            return;

        if (_charge1 == null ||
            _charge2 == null ||
            _charge3 == null)
        {
            return;
        }

        int progress = Math.Clamp(
            OverchargeHelper.GetOverchargeAmount(
                _player
            ),
            0,
            3
        );

        if (progress == _lastProgress)
            return;

        if (_lastProgress < 0)
        {
            SynchronizeDisplay();
            return;
        }

        int previousProgress =
            _lastProgress;

        if (progress > previousProgress)
        {
            PlayGainAnimations(
                previousProgress,
                progress
            );
        }
        else
        {
            PlayConsumeAnimations(
                previousProgress,
                progress
            );
        }

        /*
         * Keep all charges that remain active visible.
         * Consumed charges are hidden by their tween callbacks.
         */
        if (progress >= 1)
        {
            _charge1.Visible = true;
            _charge1.Modulate = Colors.White;
        }

        if (progress >= 2)
        {
            _charge2.Visible = true;
            _charge2.Modulate = Colors.White;
        }

        if (progress >= 3)
        {
            _charge3.Visible = true;
            _charge3.Modulate = Colors.White;
        }

        _lastProgress = progress;
    }

    private void OnHovered()
    {
        if (_hoverTip == null)
            return;

        NHoverTipSet.Clear();

        var tip =
            NHoverTipSet.CreateAndShow(
                this,
                _hoverTip
            );

        if (tip == null)
            return;

        tip.GlobalPosition =
            GlobalPosition +
            new Vector2(-75f, -350f);

        tip.MouseFilter =
            MouseFilterEnum.Ignore;
    }

    private void OnUnhovered()
    {
        NHoverTipSet.Remove(this);
    }

    public override void _ExitTree()
    {
        NHoverTipSet.Remove(this);

        if (Instance == this)
            Instance = null;

        _display = null;

        _charge1 = null;
        _charge2 = null;
        _charge3 = null;

        _anim = null;
        _player = null;
        _hoverTip = null;
    }
}

[HarmonyPatch(
    typeof(NEnergyCounter),
    nameof(NEnergyCounter._Ready)
)]
public static class ChargeDisplayOverlayPatch
{
    public static void Postfix(
        NEnergyCounter __instance)
    {
        if (__instance == null)
            return;

        if (!GodotObject
                .IsInstanceValid(__instance))
        {
            return;
        }

        if (__instance
                .GetNodeOrNull<ChargeDisplayOverlay>(
                    "ChargeDisplayOverlay"
                ) != null)
        {
            return;
        }

        __instance.AddChild(
            new ChargeDisplayOverlay
            {
                Name =
                    "ChargeDisplayOverlay"
            }
        );
    }
}