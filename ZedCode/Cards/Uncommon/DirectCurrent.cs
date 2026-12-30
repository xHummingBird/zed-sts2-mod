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
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Mechanics;

namespace Zed.ZedCode.Cards.Uncommon;

public class DirectCurrent()
    : ZedCard(
        0,
        CardType.Attack,
        CardRarity.Uncommon,
        TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(0m),
        new ExtraDamageVar(4m),

        new CalculatedDamageVar(ValueProp.Move)
            .WithMultiplier(
                static (CardModel card, Creature? target) =>
                    card.Owner != null
                        ? OverchargeHelper.GetOverchargeAmount(card.Owner)
                        : 0)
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
            AudioHelper.PlayRandomPhrase();

            SfxCmd.Play(
                "res://Zed/sfx/from_killia/charge_thunder (2).wav");

            zed.PlayAnimation(
                ownerCreature,
                "lightning_blade");

            var timer = Stopwatch.StartNew();

            // DASH - 400MS
            await WaitUntil(timer, 400);

            zed.DashTo(
                ownerCreature,
                target,
                0.2f,
                250f,
                false,
                "lightning_blade");

            // SWING - 550MS
            await WaitUntil(timer, 550);

            SfxCmd.Play("res://Zed/sfx/hit_special.wav", 0.7f);

            SfxCmd.Play(
                "res://Zed/sfx/from_killia/charge_thunder (2).wav");

            // HIT - 600MS
            await WaitUntil(timer, 600);

            zed.PlayVfxOnTarget(
                target,
                "res://Zed/scenes/vfx.tscn",
                "thunder_rush_hit");
            
            SfxCmd.Play("res://Zed/sfx/sword_hit.wav");

            await CommonActions.CardAttack(this, target)
                .Execute(choiceContext);

            // RETREAT - 900MS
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
    }

    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Retain);
    }
}