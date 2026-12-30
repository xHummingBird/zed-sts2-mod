using System.Linq;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Context;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.HoverTips;
using Zed.ZedCode.Extensions;

namespace Zed.ZedCode.Mechanics;

public partial class SRDisplay : Control
{
    public static SRDisplay? Instance
    {
        get;
        private set;
    }

    private const string ScenePath =
        "res://Zed/scenes/sr_display.tscn";

    private static readonly Vector2 DisplayPosition =
        new(-80f, -80f);

    private static readonly Vector2 LabelPositionOffset =
        new(0f, 15f);

    private static readonly Vector2 HoverTipOffset =
        new(0f, -450f);

    private static readonly Texture2D SuperReincarnationTexture =
        GD.Load<Texture2D>(
            "res://Zed/images/charui/sr_ui.png"
        );

    private Control? _display;
    private TextureRect? _overlay;
    private RichTextLabel? _levelLabel;

    private Player? _player;

    private IHoverTip? _superReincarnationHoverTip;

    private int _lastLevel =
        int.MinValue;

    public override void _Ready()
    {
        Instance = this;

        Name =
            "ZedSuperReincarnationDisplay";

        MouseFilter =
            MouseFilterEnum.Pass;

        CallDeferred(
            nameof(Setup)
        );
    }

    private async void Setup()
    {
        if (!IsInsideTree())
            return;

        /*
         * Wait for the local combat player.
         */
        for (int i = 0; i < 60; i++)
        {
            var state =
                CombatManager.Instance?
                    .DebugOnlyGetState();

            Player? player =
                state?.Players.FirstOrDefault(
                    currentPlayer =>
                        LocalContext.IsMe(currentPlayer)
                );

            if (player != null)
            {
                if (player.Character
                    is not Character.Zed)
                {
                    QueueFree();
                    return;
                }

                _player =
                    player;

                break;
            }

            SceneTree? tree =
                GetTree();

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
                ScenePath
            );

        if (scene == null)
        {
            GD.PushError(
                $"[Zed Super Reincarnation] Failed to load {ScenePath}"
            );

            QueueFree();
            return;
        }

        _display =
            scene.Instantiate<Control>();

        AddChild(
            _display
        );

        _display.SetAnchorsPreset(
            LayoutPreset.BottomLeft
        );

        _display.Position =
            DisplayPosition;

        GetSceneNodes();

        if (!ValidateRequiredNodes())
        {
            QueueFree();
            return;
        }

        ConfigureDisplay();
        ConfigureLabel();
        ConfigureHoverTip();

        ResetDisplayState();
        UpdateDisplay();
    }

    private void GetSceneNodes()
    {
        if (_display == null)
            return;

        _overlay =
            _display.GetNodeOrNull<TextureRect>(
                "Overlay"
            );

        _levelLabel =
            _display.GetNodeOrNull<RichTextLabel>(
                "RichTextLabel"
            );
    }

    private bool ValidateRequiredNodes()
    {
        bool valid =
            _display != null &&
            _overlay != null &&
            _levelLabel != null;

        if (!valid)
        {
            GD.PushError(
                "[Zed Super Reincarnation] sr_display.tscn must " +
                "contain Overlay and RichTextLabel."
            );
        }

        return valid;
    }

    private void ConfigureDisplay()
    {
        if (_display == null ||
            _overlay == null)
        {
            return;
        }

        _display.MouseFilter =
            MouseFilterEnum.Stop;

        _overlay.Texture =
            SuperReincarnationTexture;

        _overlay.Visible =
            true;

        /*
         * Let the root Control handle hovering.
         */
        _overlay.MouseFilter =
            MouseFilterEnum.Ignore;

        _display.MouseEntered +=
            OnSuperReincarnationHovered;

        _display.MouseExited +=
            OnSuperReincarnationUnhovered;
    }

    private void ConfigureLabel()
    {
        if (_levelLabel == null)
            return;

        _levelLabel.Visible =
            true;

        _levelLabel.MouseFilter =
            MouseFilterEnum.Ignore;

        Font? font =
            GD.Load<Font>(
                "res://themes/kreon_bold_shared.tres"
            );

        if (font != null)
        {
            _levelLabel.AddThemeFontOverride(
                "font",
                font
            );

            _levelLabel.AddThemeFontOverride(
                "normal_font",
                font
            );
        }

        _levelLabel.AddThemeFontSizeOverride(
            "normal_font_size",
            28
        );

        _levelLabel.AddThemeColorOverride(
            "default_color",
            Colors.White
        );

        _levelLabel.AddThemeColorOverride(
            "font_outline_color",
            new Color(
                0.03f,
                0.03f,
                0.03f
            )
        );

        _levelLabel.AddThemeConstantOverride(
            "outline_size",
            7
        );

        _levelLabel.BbcodeEnabled =
            true;

        _levelLabel.FitContent =
            true;

        _levelLabel.Position +=
            LabelPositionOffset;

        _levelLabel.PivotOffset =
            _levelLabel.Size / 2f;
    }

    private void ConfigureHoverTip()
    {
        _superReincarnationHoverTip =
            ZedStaticHoverTips.SuperReincarnation;
    }

    public override void _Process(
        double delta)
    {
        UpdateDisplay();
    }

    private void UpdateDisplay()
    {
        if (_player == null ||
            _levelLabel == null)
        {
            return;
        }

        int level =
            SuperReincarnationManager.GetLevel(
                _player
            );

        if (level == _lastLevel)
            return;

        SetLevelDisplay(
            level
        );
    }

    private void SetLevelDisplay(
        int level)
    {
        if (_player == null)
            return;

        int previous =
            _lastLevel;

        int maxLevel =
            SuperReincarnationManager.GetMaxLevel(
                _player
            );

        _lastLevel =
            Mathf.Clamp(
                level,
                0,
                maxLevel
            );

        /*
         * Only animate actual level increases.
         * Initial setup does not animate.
         */
        if (previous != int.MinValue &&
            _lastLevel > previous)
        {
            PlayGainAnimation();
        }

        if (_overlay == null ||
            _levelLabel == null)
        {
            return;
        }

        _overlay.Texture =
            SuperReincarnationTexture;

        _overlay.Visible =
            true;

        _levelLabel.Visible =
            true;

        _levelLabel.Text =
            $"[center]{_lastLevel}[/center]";
    }

    private void PlayGainAnimation()
    {
        if (_levelLabel == null)
            return;

        /*
         * Grow from the center.
         */
        _levelLabel.PivotOffset =
            _levelLabel.Size / 2f;

        _levelLabel.Scale =
            Vector2.One;

        Tween tween =
            CreateTween();

        tween.SetParallel();

        tween.TweenProperty(
            _levelLabel,
            "scale",
            new Vector2(
                1.35f,
                1.35f
            ),
            0.08f
        );

        tween.TweenProperty(
                _levelLabel,
                "scale",
                Vector2.One,
                0.12f
            )
            .SetDelay(
                0.08f
            );
    }

    private void OnSuperReincarnationHovered()
    {
        if (_display == null ||
            _superReincarnationHoverTip == null)
        {
            return;
        }

        NHoverTipSet.Clear();

        Control? tip =
            NHoverTipSet.CreateAndShow(
                _display,
                _superReincarnationHoverTip
            );

        if (tip == null)
            return;

        tip.GlobalPosition =
            _display.GlobalPosition +
            HoverTipOffset;

        tip.MouseFilter =
            MouseFilterEnum.Ignore;
    }

    private void OnSuperReincarnationUnhovered()
    {
        if (_display == null)
            return;

        NHoverTipSet.Remove(
            _display
        );
    }

    private void ResetDisplayState()
    {
        _lastLevel =
            int.MinValue;

        if (_overlay != null)
        {
            _overlay.Texture =
                SuperReincarnationTexture;

            _overlay.Visible =
                true;
        }

        if (_levelLabel != null)
        {
            _levelLabel.Visible =
                true;

            _levelLabel.Scale =
                Vector2.One;

            _levelLabel.Text =
                "[center]0[/center]";
        }
    }

    public override void _ExitTree()
    {
        if (Instance == this)
        {
            Instance =
                null;
        }

        if (_display != null)
        {
            _display.MouseEntered -=
                OnSuperReincarnationHovered;

            _display.MouseExited -=
                OnSuperReincarnationUnhovered;

            NHoverTipSet.Remove(
                _display
            );
        }

        _superReincarnationHoverTip =
            null;

        _player =
            null;

        _overlay =
            null;

        _levelLabel =
            null;

        _display =
            null;
    }
}

[HarmonyPatch(
    typeof(NEnergyCounter),
    nameof(NEnergyCounter._Ready)
)]
public static class ZedSuperReincarnationDisplayOverlayPatch
{
    public static void Postfix(
        NEnergyCounter __instance)
    {
        if (__instance == null)
            return;

        if (!GodotObject.IsInstanceValid(
                __instance))
        {
            return;
        }

        var state =
            CombatManager.Instance?
                .DebugOnlyGetState();

        Player? player =
            state?.Players.FirstOrDefault(
                currentPlayer =>
                    LocalContext.IsMe(currentPlayer)
            );

        if (player?.Character
            is not Character.Zed)
        {
            return;
        }

        if (__instance
                .GetNodeOrNull<SRDisplay>(
                    "SRDisplay"
                ) != null)
        {
            return;
        }

        __instance.AddChild(
            new SRDisplay
            {
                Name =
                    "SRDisplay"
            }
        );
    }
}