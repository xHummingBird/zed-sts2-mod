using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Rare;

public class LightningAnnihilation()
    : ZedCard(
        1,
        CardType.Attack,
        CardRarity.Rare,
        TargetType.AnyEnemy)
{
    // =============================================================
    // TARGETING
    // =============================================================

    private bool IsOvercharged =>
        Owner?.Creature.HasPower<OverchargePower>() == true;

    public override TargetType TargetType =>
        IsOvercharged
            ? TargetType.AllEnemies
            : TargetType.AnyEnemy;

    protected override bool ShouldGlowGoldInternal =>
        IsOvercharged;

    // =============================================================
    // DYNAMIC VARIABLES
    // =============================================================

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(8, ValueProp.Move),
        new PowerVar<StaticPower>(1),
        new PowerVar<VulnerablePower>(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<OverchargePower>(),
        HoverTipFactory.FromPower<StaticPower>(),
        HoverTipFactory.FromPower<VulnerablePower>()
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

        bool overcharged = IsOvercharged;

        var enemies =
            CombatState.HittableEnemies.ToList();

        if (enemies.Count == 0)
            return;

        Creature? target =
            overcharged
                ? enemies.LastOrDefault()
                : play.Target;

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
                // =================================================
                // START ANIMATION - 0MS
                // =================================================

                AudioHelper.PlayRandomPhrase();

                SfxCmd.Play(
                    "res://Zed/sfx/from_killia/charge_thunder (2).wav");

                zed.PlayAnimation(
                    ownerCreature,
                    "lightning_blade");

                var timer = Stopwatch.StartNew();

                // =================================================
                // DASH
                //
                // NORMAL:      400MS, DISTANCE 250
                // OVERCHARGED: 350MS, DISTANCE -250
                // =================================================

                await WaitUntil(
                    timer,
                    overcharged ? 350 : 400);

                zed.DashTo(
                    ownerCreature,
                    target,
                    0.2f,
                    overcharged ? -250f : 250f,
                    false,
                    "lightning_blade");

                // =================================================
                // SWING - 550MS
                // =================================================

                await WaitUntil(timer, 550);

                SfxCmd.Play(
                    "res://Zed/sfx/sword_swing.wav");

                SfxCmd.Play(
                    "res://Zed/sfx/from_killia/charge_thunder (2).wav");

                // =================================================
                // HIT - 600MS
                // =================================================

                await WaitUntil(timer, 600);

                if (overcharged)
                {
                    foreach (var enemy in enemies)
                    {
                        zed.PlayVfxOnTarget(
                            enemy,
                            "res://Zed/scenes/vfx.tscn",
                            "thunder_rush_hit");
                    }
                }
                else
                {
                    zed.PlayVfxOnTarget(
                        target,
                        "res://Zed/scenes/vfx.tscn",
                        "thunder_rush_hit");
                }

                // =================================================
                // DAMAGE
                // =================================================

                await CommonActions.CardAttack(this, target)
                    .Execute(choiceContext);

                // =================================================
                // RETREAT - 900MS
                // =================================================

                await WaitUntil(timer, 900);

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
            // APPLY DEBUFFS
            // =====================================================

            var debuffTargets =
                overcharged
                    ? enemies
                    : [target];

            foreach (var enemy in debuffTargets)
            {
                await PowerCmd.Apply<StaticPower>(
                    choiceContext,
                    enemy,
                    DynamicVars["StaticPower"].BaseValue,
                    ownerCreature,
                    this);

                await PowerCmd.Apply<VulnerablePower>(
                    choiceContext,
                    enemy,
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
        DynamicVars["StaticPower"].UpgradeValueBy(1m);
        DynamicVars.Vulnerable.UpgradeValueBy(1m);

        AddKeyword(CardKeyword.Innate);
    }
}