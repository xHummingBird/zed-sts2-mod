using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Common;

public class VoltaicShot()
    : ZedCard(
        1,
        CardType.Attack,
        CardRarity.Common,
        TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(10, ValueProp.Move),
        new PowerVar<StaticPower>(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<OverchargePower>(),
        HoverTipFactory.FromPower<StaticPower>()
    ];

    protected override bool ShouldGlowGoldInternal =>
        Owner?.Creature.HasPower<OverchargePower>() == true;

    // =============================================================
    // TIMING HELPER
    // =============================================================

    private static async Task WaitUntil(
        Stopwatch timer,
        int milliseconds)
    {
        int remaining =
            milliseconds - (int)timer.ElapsedMilliseconds;

        if (remaining > 0)
            await Task.Delay(remaining);
    }

    // =============================================================
    // PLAY
    // =============================================================

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;
        var target = play.Target;

        if (target == null)
            return;

        bool overcharged =
            ownerCreature?.HasPower<OverchargePower>() == true;

        ulong netId =
            RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (ownerCreature != null &&
                Owner?.Character is Character.Zed zed)
            {
                // =================================================
                // START - 0MS
                // =================================================

                AudioHelper.PlayRandomPhrase();

                zed.PlayAnimation(
                    ownerCreature,
                    "voltaic");

                var timer = Stopwatch.StartNew();

                // =================================================
                // CHARGE SFX - 200MS
                // =================================================

                await WaitUntil(timer, 200);

                SfxCmd.Play(
                    "res://Zed/sfx/from_killia/charge_thunder (2).wav");

                // =================================================
                // SWING SFX - 500MS
                // =================================================

                await WaitUntil(timer, 500);

                SfxCmd.Play(
                    "res://Zed/sfx/from_tifa/final_heaven_swing_2.wav");

                // =================================================
                // KICK SFX - 900MS
                // =================================================

                await WaitUntil(timer, 900);

                SfxCmd.Play(
                    "res://Zed/sfx/from_tifa/kick_hard.wav");

                // =================================================
                // PROJECTILE LAUNCH - 1033MS
                // =================================================

                await WaitUntil(timer, 1033);

                SfxCmd.Play(
                    "res://Zed/sfx/from_tifa/kick_hit_hard.wav");

                await zed.PlayProjectile(
                    ownerCreature,
                    target,
                    "voltaic",
                    new Vector2(150, 0),
                    0f,
                    0.15f);

                // =================================================
                // PROJECTILE IMPACT - APPROX. 1183MS
                // =================================================

                SfxCmd.Play(
                    "res://Zed/sfx/from_killia/charged_thunder (2).wav");

                zed.PlayVfxOnTarget(
                    target,
                    "res://Zed/scenes/vfx.tscn",
                    "thunder_rush_hit");
            }

            // =====================================================
            // DAMAGE
            // =====================================================

            await CommonActions.CardAttack(this, target)
                .Execute(choiceContext);

            // =====================================================
            // OVERCHARGE: APPLY STATIC TO ALL ENEMIES
            // =====================================================

            if (overcharged && ownerCreature != null)
            {
                foreach (var enemy in CombatState.HittableEnemies)
                {
                    await PowerCmd.Apply<StaticPower>(
                        choiceContext,
                        enemy,
                        DynamicVars["StaticPower"].BaseValue,
                        ownerCreature,
                        this);
                }
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(4m);
        DynamicVars["StaticPower"].UpgradeValueBy(1m);
    }
}