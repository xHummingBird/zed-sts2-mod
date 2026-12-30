using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Cards.Rare;

public class ShortCircuit()
    : ZedCard(
        2,
        CardType.Attack,
        CardRarity.Rare,
        TargetType.AnyEnemy)
{
    // =============================================================
    // DYNAMIC DAMAGE
    // =============================================================

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(7m),
        new ExtraDamageVar(2m),

        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier(
                static (CardModel card, Creature? target) =>
                    card.Owner != null
                        ? OverchargeRelicBase
                            .GetForPlayer(card.Owner)?
                            .DischargesThisCombat ?? 0
                        : 0)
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

                zed.DashTo(
                    ownerCreature,
                    target,
                    0.2f,
                    200f,
                    false,
                    "uppercut");

                // =================================================
                // SWING - 150MS
                // =================================================

                await WaitUntil(timer, 150);

                SfxCmd.Play(
                    "res://Zed/sfx/from_tifa/punch_swing_1.wav");

                // =================================================
                // HIT - 200MS
                // =================================================

                await WaitUntil(timer, 200);

                zed.PlayVfxOnTarget(
                    target,
                    "res://Zed/scenes/vfx.tscn",
                    "thunder_rush_hit");

                await CommonActions.CardAttack(this, target)
                    .WithHitFx(
                        null,
                        "res://Zed/sfx/from_tifa/punch_hit_hard.wav")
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
                await CommonActions.CardAttack(this, target)
                    .WithHitFx(
                        null,
                        "res://Zed/sfx/from_tifa/punch_hit_hard.wav")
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
        DynamicVars.CalculationBase.UpgradeValueBy(2m);
        DynamicVars.ExtraDamage.UpgradeValueBy(1m);
    }
}