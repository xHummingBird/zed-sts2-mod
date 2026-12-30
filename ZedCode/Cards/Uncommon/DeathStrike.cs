using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Cards.Uncommon;

public class DeathStrike() : ZedCard(
    2,
    CardType.Attack,
    CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(
            6m),

        new CalculationExtraVar(
            2m),

        new CalculatedDamageVar(
            ValueProp.Move)
            .WithMultiplier(
                (CardModel card, Creature? _) =>
                    card.Owner
                        .GetRelic<ZedsHeart>()?
                        .SuperReincarnationLevel ?? 0)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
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
                "res://Zed/sfx/from_tifa/" +
                "punch_swing_1.wav");

            await Task.Delay(50);

            zed.PlayVfxOnTarget(
                play.Target,
                "res://Zed/scenes/vfx.tscn",
                "hit");

            await DamageCmd.Attack(
                    DynamicVars.CalculatedDamage)
                .FromCard(
                    this,
                    play)
                .Targeting(
                    play.Target)
                .WithHitFx(
                    null,
                    "res://Zed/sfx/from_killia/" +
                    "punch_normal.mp3")
                .Execute(
                    choiceContext);

            await zed.Retreat(
                ownerCreature,
                duration: 0.2f);
        }
        else
        {
            await DamageCmd.Attack(
                    DynamicVars.CalculatedDamage)
                .FromCard(
                    this,
                    play)
                .Targeting(
                    play.Target)
                .WithHitFx(
                    null,
                    "res://Zed/sfx/from_killia/" +
                    "punch_normal.mp3")
                .Execute(
                    choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.CalculationExtra
            .UpgradeValueBy(
                1m);
    }
}