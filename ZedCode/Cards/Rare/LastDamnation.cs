using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Cards.Rare;

public class LastDamnation()
    : ZedCard(
        8,
        CardType.Attack,
        CardRarity.Rare,
        TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(35m, ValueProp.Move)
    ];

    public override Task AfterCardEnteredCombat(CardModel card)
    {
        if (card != this)
            return Task.CompletedTask;

        if (IsClone)
            return Task.CompletedTask;

        UpdateDischargeDiscount();

        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != Owner)
            return Task.CompletedTask;

        UpdateDischargeDiscount();

        return Task.CompletedTask;
    }
    
    private int _lastAppliedDischargeCount;

    private void UpdateDischargeDiscount()
    {
        int currentCount =
            Owner == null
                ? 0
                : OverchargeRelicBase.GetForPlayer(Owner)?
                    .DischargesThisCombat ?? 0;

        int difference =
            currentCount - _lastAppliedDischargeCount;

        if (difference <= 0)
            return;

        EnergyCost.AddThisCombat(-difference);

        _lastAppliedDischargeCount = currentCount;
    }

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
                var lastEnemy =
                    CombatState.HittableEnemies.Last();

                // =================================================
                // START - 0MS
                // =================================================

                AudioHelper.PlayRandomPhrase();

                zed.PlayAnimation(
                    ownerCreature,
                    "charge");

                SfxCmd.Play(
                    "res://Zed/sfx/from_killia/charge_thunder (1).wav");

                var timer = Stopwatch.StartNew();

                // =================================================
                // DASH - 800MS
                // =================================================

                await WaitUntil(timer, 800);

                SfxCmd.Play(
                    "res://Zed/sfx/from_killia/charge_thunder (2).wav");

                // Dash past the last enemy over 200ms.
                // Do not await immediately.
                Task dashTask = zed.DashTo(
                    ownerCreature,
                    lastEnemy,
                    durationSeconds: 0.2f,
                    distance: -500f,
                    dashBehind: false,
                    overrideAnim: "damnation");

                // =================================================
                // KICK SFX - 900MS
                // =================================================

                await WaitUntil(timer, 900);

                SfxCmd.Play(
                    "res://Zed/sfx/from_tifa/kick_hard.wav");

                // =================================================
                // CHI SFX - 1000MS
                // =================================================

                await WaitUntil(timer, 1000);

                await dashTask;

                SfxCmd.Play(
                    "res://Zed/sfx/from_tifa/chi_sfx.wav");

                // =================================================
                // SECOND CHI SFX - 1100MS
                // =================================================

                await WaitUntil(timer, 1100);

                SfxCmd.Play(
                    "res://Zed/sfx/from_tifa/chi_sfx_2.wav");

                // =================================================
                // HIT - 1200MS
                // =================================================

                await WaitUntil(timer, 1200);

                foreach (var enemy in CombatState.HittableEnemies)
                {
                    zed.PlayVfxOnTarget(
                        enemy,
                        "res://Zed/scenes/vfx.tscn",
                        "thunder_rush_hit");
                }

                await CommonActions.CardAttack(this, play.Target)
                    .Execute(choiceContext);

                // =================================================
                // RETREAT - 1800MS
                // =================================================

                await WaitUntil(timer, 1800);

                await zed.Retreat(
                    ownerCreature,
                    duration: 0.2f);
            }
            else
            {
                await CommonActions.CardAttack(this, play.Target)
                    .Execute(choiceContext);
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
        AddKeyword(CardKeyword.Retain);
    }
}