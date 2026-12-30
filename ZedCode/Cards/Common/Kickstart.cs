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
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;

namespace Zed.ZedCode.Cards.Common;

public class Kickstart()
    : ZedCard(
        1,
        CardType.Attack,
        CardRarity.Common,
        TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(4, ValueProp.Move)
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
                AudioHelper.PlayRandomAttack();

                var timer = Stopwatch.StartNew();

                // DASH - 0MS
                zed.DashTo(
                    ownerCreature,
                    target,
                    0.2f,
                    250f,
                    false,
                    "kick");

                // KICK SWING - 167MS
                await WaitUntil(timer, 167);

                SfxCmd.Play(
                    "res://Zed/sfx/from_tifa/kick_up.wav");

                // HIT - 200MS
                await WaitUntil(timer, 200);

                SfxCmd.Play(
                    "res://Zed/sfx/from_tifa/kick_hit_2.wav");

                zed.PlayVfxOnTarget(
                    target,
                    "res://Zed/scenes/vfx.tscn",
                    "hit");

                await CommonActions.CardAttack(this, target)
                    .Execute(choiceContext);

                // RETREAT
                await zed.Retreat(
                    ownerCreature,
                    duration: 0.2f);
            }
            else
            {
                await CommonActions.CardAttack(this, target)
                    .Execute(choiceContext);
            }

            // =====================================================
            // RANDOM 0-COST CARD FROM DISCARD
            // =====================================================

            var eligibleCards =
                PileType.Discard.GetPile(Owner)
                    .Cards
                    .Where(card =>
                        card.EnergyCost.GetWithModifiers(
                            CostModifiers.All) == 0 &&
                        !card.EnergyCost.CostsX)
                    .ToList();

            if (eligibleCards.Count > 0)
            {
                int randomIndex =
                    Owner.RunState.Rng.CombatCardSelection
                        .NextInt(eligibleCards.Count);

                await CardPileCmd.Add(
                    eligibleCards[randomIndex],
                    PileType.Hand);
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
    }
}