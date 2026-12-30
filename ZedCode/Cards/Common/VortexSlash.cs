using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Common;

public class VortexSlash()
    : ZedCard(
        1,
        CardType.Attack,
        CardRarity.Common,
        TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(7, ValueProp.Move)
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
        var enemies =
            CombatState.HittableEnemies.ToList();

        if (enemies.Count == 0)
            return;

        var lastEnemy =
            enemies.Last();

        ulong netId =
            RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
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

                // DASH - 350MS
                await WaitUntil(timer, 350);

                zed.DashTo(
                    ownerCreature,
                    lastEnemy,
                    0.2f,
                    -250f,
                    false,
                    "lightning_blade");

                // SWING - 550MS
                await WaitUntil(timer, 550);

                SfxCmd.Play(
                    "res://Zed/sfx/sword_swing.wav");

                SfxCmd.Play(
                    "res://Zed/sfx/from_killia/charge_thunder (2).wav");

                // HIT - 600MS
                await WaitUntil(timer, 600);

                foreach (var enemy in enemies)
                {
                    zed.PlayVfxOnTarget(
                        enemy,
                        "res://Zed/scenes/vfx.tscn",
                        "thunder_rush_hit");
                }

                await CommonActions.CardAttack(this, play.Target)
                    .Execute(choiceContext);

                // RETREAT - 900MS
                await WaitUntil(timer, 900);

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

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}