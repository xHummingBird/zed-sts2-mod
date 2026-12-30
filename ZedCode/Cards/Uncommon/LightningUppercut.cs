using System.Diagnostics;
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

namespace Zed.ZedCode.Cards.Uncommon;

public class LightningUppercut()
    : ZedCard(
        2,
        CardType.Attack,
        CardRarity.Uncommon,
        TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(11, ValueProp.Move)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<OverchargePower>()
    ];

    protected override bool ShouldGlowGoldInternal =>
        Owner?.Creature.HasPower<OverchargePower>() == true;

    private static async Task WaitUntil(
        Stopwatch timer,
        int milliseconds)
    {
        int remaining =
            milliseconds - (int)timer.ElapsedMilliseconds;

        if (remaining > 0)
            await Task.Delay(remaining);
    }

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

            // Next Attack costs 0.
            await PowerCmd.Apply<FreeAttackPower>(
                choiceContext,
                ownerCreature,
                1,
                ownerCreature,
                this);

// While Overcharged, next Skill also costs 0.
            if (overcharged)
            {
                await PowerCmd.Apply<FreeSkillPower>(
                    choiceContext,
                    ownerCreature,
                    1,
                    ownerCreature,
                    this);
            }
        }
        finally
        {
            CenterCardCinematic.End(netId);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}