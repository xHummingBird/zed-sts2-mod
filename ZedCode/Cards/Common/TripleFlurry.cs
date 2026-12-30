using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;

namespace Zed.ZedCode.Cards.Common;

public class TripleFlurry()
    : ZedCard(
        1,
        CardType.Attack,
        CardRarity.Common,
        TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(3m, ValueProp.Move),
        new HitCountVar(3),
        new CardsVar(1)
    ];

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

        ulong netId =
            RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (ownerCreature != null &&
                Owner?.Character is Character.Zed zed)
            {
                AudioHelper.PlayRandomPhrase();

                var timer = Stopwatch.StartNew();

                // =================================================
                // DASH - 0MS
                // =================================================

                Task dashTask = zed.DashTo(
                    ownerCreature,
                    target,
                    durationSeconds: 0.2f,
                    distance: 250f,
                    dashBehind: false,
                    overrideAnim: "triple");

                // =================================================
                // FIRST SWING - 150MS
                // =================================================

                await WaitUntil(timer, 150);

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
                        // FIRST HIT - 200MS
                        // =========================================

                        if (hitIndex == 1)
                        {
                            await WaitUntil(timer, 200);

                            await dashTask;
                        }

                        // =========================================
                        // SECOND HIT - 367MS
                        // =========================================

                        else if (hitIndex == 2)
                        {
                            await WaitUntil(timer, 317);

                            SfxCmd.Play(
                                "res://Zed/sfx/from_tifa/punch_swing_2.wav");

                            await WaitUntil(timer, 367);
                        }

                        // =========================================
                        // THIRD HIT - 600MS
                        // =========================================

                        else if (hitIndex == 3)
                        {
                            await WaitUntil(timer, 550);

                            SfxCmd.Play(
                                "res://Zed/sfx/from_tifa/kick_up.wav");

                            await WaitUntil(timer, 600);
                        }

                        // =========================================
                        // HIT VFX + SFX
                        // =========================================

                        zed.PlayVfxOnTarget(
                            target,
                            "res://Zed/scenes/vfx.tscn",
                            "hit");

                        SfxCmd.Play(
                            "res://Zed/sfx/from_killia/punch_normal.mp3");
                    })
                    .Execute(choiceContext);

                // =================================================
                // RETREAT
                // =================================================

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
            // DRAW CARDS
            // =====================================================

            await CardPileCmd.Draw(
                choiceContext,
                DynamicVars.Cards.IntValue,
                Owner);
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
        DynamicVars.Damage.UpgradeValueBy(1m);
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}