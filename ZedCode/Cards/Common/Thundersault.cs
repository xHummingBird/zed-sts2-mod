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

namespace Zed.ZedCode.Cards.Common;

public class Thundersault()
    : ZedCard(
        1,
        CardType.Attack,
        CardRarity.Common,
        TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(6, ValueProp.Move),
        new PowerVar<SunderPower>(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<SunderPower>()
    ];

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

        if (ownerCreature != null &&
            Owner?.Character is Character.Zed zed)
        {
            CenterCardCinematic.Start(RunManager.Instance.NetService.NetId);
            // START - 0MS
            AudioHelper.PlayRandomAttack();

            var timer = Stopwatch.StartNew();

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
            // HIT - 200MS
            await WaitUntil(timer, 200);

            SfxCmd.Play(
                "res://Zed/sfx/from_tifa/kick_hit_2.wav");

            SfxCmd.Play(
                "res://Zed/sfx/from_killia/charge_thunder (2).wav");

            zed.PlayVfxOnTarget(
                target,
                "res://Zed/scenes/vfx.tscn",
                "thunder_rush_hit");

            await CommonActions.CardAttack(this, target)
                .Execute(choiceContext);

            // RETREAT
            await zed.Retreat(
                ownerCreature,
                duration: 0.2f);

            CenterCardCinematic.End(RunManager.Instance.NetService.NetId);
        }
        else
        {
            await CommonActions.CardAttack(this, target)
                .Execute(choiceContext);
        }
        // APPLY VULNERABLE AFTER RETREAT
        await PowerCmd.Apply<SunderPower>(
            choiceContext,
            target,
            DynamicVars["SunderPower"].BaseValue,
            ownerCreature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars["SunderPower"].UpgradeValueBy(1m);
    }
}