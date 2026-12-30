using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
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

namespace Zed.ZedCode.Cards.Uncommon;

public class PlasmaDrive()
    : ZedCard(
        2,
        CardType.Attack,
        CardRarity.Uncommon,
        TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6m, ValueProp.Move),
        new HitCountVar(2),
        new EnergyVar(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromKeyword(CardKeyword.Retain)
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

        ulong netId =
            RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (ownerCreature != null &&
                Owner?.Character is Character.Zed zed &&
                CombatState.HittableEnemies.Count > 0)
            {
                var enemies =
                    CombatState.HittableEnemies.ToList();

                var firstEnemy =
                    enemies.First();

                var lastEnemy =
                    enemies.Last();

                // =================================================
                // START ANIMATION - 0MS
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

                // Dash through the entire enemy formation.
                // Do not await immediately.
                Task firstDash = zed.DashTo(
                    ownerCreature,
                    lastEnemy,
                    durationSeconds: 0.15f,
                    distance: -250f,
                    dashBehind: false,
                    overrideAnim: "plasma");

                // =================================================
                // FIRST SWING - 550MS
                // =================================================

                await WaitUntil(timer, 550);

                SfxCmd.Play(
                    "res://Zed/sfx/from_tifa/punch_swing_1.wav");

                // =================================================
                // TWO-HIT AOE ATTACK
                // =================================================

                int hitIndex = 0;

                await DamageCmd.Attack(
                        DynamicVars.Damage.BaseValue)
                    .WithHitCount(
                        DynamicVars.HitCount.IntValue)
                    .FromCard(this, play)
                    .TargetingAllOpponents(CombatState)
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

                            foreach (var enemy in CombatState.HittableEnemies)
                            {
                                zed.PlayVfxOnTarget(
                                    enemy,
                                    "res://Zed/scenes/vfx.tscn",
                                    "thunder_rush_hit");
                            }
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
                                firstEnemy,
                                durationSeconds: 0.1f,
                                distance: -300f,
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

                            await secondDash;
                            SfxCmd.Play(
                                "res://Zed/sfx/sword_hit.wav");
                            foreach (var enemy in CombatState.HittableEnemies)
                            {
                                zed.PlayVfxOnTarget(
                                    enemy,
                                    "res://Zed/scenes/vfx.tscn",
                                    "thunder_rush_hit");
                            }
                        }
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
                // Fallback without custom animation.
                await DamageCmd.Attack(
                        DynamicVars.Damage.BaseValue)
                    .WithHitCount(
                        DynamicVars.HitCount.IntValue)
                    .FromCard(this, play)
                    .TargetingAllOpponents(CombatState)
                    .Execute(choiceContext);
            }

            // =====================================================
            // RETAIN HAND
            // =====================================================

            await PowerCmd.Apply<RetainHandPower>(
                choiceContext,
                Owner.Creature,
                1m,
                Owner.Creature,
                this);

            // =====================================================
            // ENERGY NEXT TURN
            // =====================================================

            await PowerCmd.Apply<EnergyNextTurnPower>(
                choiceContext,
                Owner.Creature,
                DynamicVars.Energy.BaseValue,
                Owner.Creature,
                this);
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
    }
}