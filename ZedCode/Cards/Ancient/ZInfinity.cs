using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Ancient;

public class ZInfinity()
    : ZedCard(
        1,
        CardType.Attack,
        CardRarity.Ancient,
        TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(7m, ValueProp.Move),
        new HitCountVar(3),
        new PowerVar<VulnerablePower>(3)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<OverchargePower>(),
        HoverTipFactory.FromPower<VulnerablePower>()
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
                    "plasma");

                var timer = Stopwatch.StartNew();

                // =================================================
                // CHARGE - 133MS
                // =================================================

                await WaitUntil(timer, 133);

                SfxCmd.Play(
                    "res://Zed/sfx/from_killia/charge_thunder (2).wav");

                // =================================================
                // FIRST DASH - 450MS
                // =================================================

                await WaitUntil(timer, 450);

                SfxCmd.Play(
                    "res://Zed/sfx/from_killia/charge_thunder (1).wav");

                Task firstDash = zed.DashTo(
                    ownerCreature,
                    target,
                    durationSeconds: 0.15f,
                    distance: -350f,
                    dashBehind: false,
                    overrideAnim: "plasma");

                // =================================================
                // FIRST SWING - 550MS
                // =================================================

                await WaitUntil(timer, 550);

                SfxCmd.Play(
                    "res://Zed/sfx/from_tifa/punch_swing_1.wav");

                // =================================================
                // THREE-HIT ATTACK
                // =================================================

                int hitIndex = 0;

                await DamageCmd.Attack(
                        DynamicVars.Damage.BaseValue)
                    .WithHitCount(
                        DynamicVars.HitCount.IntValue)
                    .FromCard(this, play)
                    .Targeting(target)
                    .WithNoAttackerAnim()
                    .WithWaitBeforeHit(0f, 0f)
                    .BeforeDamage(async () =>
                    {
                        hitIndex++;

                        // =========================================
                        // FIRST HIT - 600MS
                        // =========================================

                        if (hitIndex == 1)
                        {
                            await WaitUntil(timer, 600);

                            await firstDash;

                            SfxCmd.Play(
                                "res://Zed/sfx/from_tifa/punch_hit_hard.wav");

                            zed.PlayVfxOnTarget(
                                target,
                                "res://Zed/scenes/vfx.tscn",
                                "thunder_rush_hit");
                        }

                        // =========================================
                        // SECOND HIT - 900MS
                        // =========================================

                        else if (hitIndex == 2)
                        {
                            // SECOND DASH - 800MS
                            await WaitUntil(timer, 800);

                            Task secondDash = zed.DashTo(
                                ownerCreature,
                                target,
                                durationSeconds: 0.1f,
                                distance: -500f,
                                dashBehind: false,
                                overrideAnim: "plasma");

                            // SECOND SWING - 850MS
                            await WaitUntil(timer, 850);

                            SfxCmd.Play(
                                "res://Zed/sfx/sword_swing.wav");

                            SfxCmd.Play(
                                "res://Zed/sfx/from_killia/charge_thunder (2).wav");

                            // SECOND IMPACT - 900MS
                            await WaitUntil(timer, 900);
                            
                            SfxCmd.Play(
                                "res://Zed/sfx/sword_hit.wav");

                            await secondDash;

                            zed.PlayVfxOnTarget(
                                target,
                                "res://Zed/scenes/vfx.tscn",
                                "thunder_rush_hit");
                        }

                        // =========================================
                        // THIRD HIT - INFINITY
                        // =========================================

                        else if (hitIndex == 3)
                        {
                            // INFINITY START - 1000MS
                            await WaitUntil(timer, 1000);

                            zed.PlayAnimation(
                                ownerCreature,
                                "infinity");

                            SfxCmd.Play(
                                "res://Zed/sfx/from_tifa/kick_hard.wav");

                            // CHI SFX - 1100MS
                            await WaitUntil(timer, 1100);

                            SfxCmd.Play(
                                "res://Zed/sfx/from_tifa/chi_sfx.wav");

                            // SECOND CHI SFX - 1200MS
                            await WaitUntil(timer, 1200);

                            SfxCmd.Play(
                                "res://Zed/sfx/from_tifa/chi_sfx_2.wav");

                            // FINAL IMPACT - 1300MS
                            await WaitUntil(timer, 1300);

                            zed.PlayVfxOnTarget(
                                target,
                                "res://Zed/scenes/vfx.tscn",
                                "thunder_rush_hit");
                        }
                    })
                    .Execute(choiceContext);

                // =================================================
                // RETREAT - 2000MS
                // =================================================

                await WaitUntil(timer, 2000);

                await zed.Retreat(
                    ownerCreature,
                    duration: 0.2f);
            }
            else
            {
                await DamageCmd.Attack(
                        DynamicVars.Damage.BaseValue)
                    .WithHitCount(
                        DynamicVars.HitCount.IntValue)
                    .FromCard(this, play)
                    .Targeting(target)
                    .Execute(choiceContext);
            }

            // =====================================================
            // OVERCHARGE: APPLY VULNERABLE
            // =====================================================

            if (overcharged && ownerCreature != null)
            {
                await PowerCmd.Apply<VulnerablePower>(
                    choiceContext,
                    target,
                    DynamicVars.Vulnerable.BaseValue,
                    ownerCreature,
                    this);
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }

    // =============================================================
    // UPGRADE
    // =============================================================

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars.Vulnerable.UpgradeValueBy(1m);
    }
}