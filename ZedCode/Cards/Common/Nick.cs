using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;

namespace Zed.ZedCode.Cards.Common;

public class Nick() : ZedCard(
    0,
    CardType.Attack,
    CardRarity.Common,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(
            1m,
            ValueProp.Move),

        new HitCountVar(
            3)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        int hitCount =
            DynamicVars.Damage.PreviewValue >= 5m
                ? DynamicVars.HitCount.IntValue
                : 1;

        var ownerCreature =
            Owner?.Creature;

        if (ownerCreature != null &&
            Owner?.Character is Character.Zed zed)
        {
            AudioHelper.PlayRandomAttack();

            zed.DashTo(
                Owner.Creature,
                play.Target,
                0.2f,
                250,
                false,
                "attack");

            await Task.Delay(150);

            SfxCmd.Play(
                "res://Zed/sfx/from_tifa/punch_swing_1.wav");

            await Task.Delay(50);

            zed.PlayVfxOnTarget(
                play.Target,
                "res://Zed/scenes/vfx.tscn",
                "hit");

            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .FromCard(
                    this,
                    play)
                .WithHitCount(
                    hitCount)
                .Targeting(
                    play.Target)
                .WithHitFx(
                    null,
                    "res://Zed/sfx/from_killia/punch_normal.mp3")
                .Execute(
                    choiceContext);

            await zed.Retreat(
                ownerCreature,
                duration: 0.2f);
        }
        else
        {
            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .FromCard(
                    this,
                    play)
                .WithHitCount(
                    hitCount)
                .Targeting(
                    play.Target)
                .WithHitFx(
                    null,
                    "res://Zed/sfx/from_killia/punch_normal.mp3")
                .Execute(
                    choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.HitCount.UpgradeValueBy(
            1m);
    }
}