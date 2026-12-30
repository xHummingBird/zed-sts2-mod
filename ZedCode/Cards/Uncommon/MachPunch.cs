using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;

namespace Zed.ZedCode.Cards.Uncommon;

public class MachPunch() : ZedCard(
    0,
    CardType.Attack,
    CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(
            4m,
            ValueProp.Move)
    ];

    protected override bool ShouldGlowGoldInternal =>
        HasNotPlayedCardThisTurn;

    private bool HasNotPlayedCardThisTurn =>
        !CombatManager.Instance
            .History
            .Entries
            .OfType<CardPlayStartedEntry>()
            .Any(entry =>
                entry.CardPlay.Player == Owner &&
                entry.HappenedThisTurn(
                    CombatState));

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        /*
         * By the time OnPlay executes, Mach Punch itself may already
         * exist in CardPlayStartedEntry history.
         *
         * Therefore, count this player's card-play entries this turn.
         * If this is the only one, Mach Punch is the first card.
         */
        bool isFirstCard =
            CombatManager.Instance
                .History
                .Entries
                .OfType<CardPlayStartedEntry>()
                .Count(entry =>
                    entry.CardPlay.Player == Owner &&
                    entry.HappenedThisTurn(
                        CombatState)) <= 1;

        int hitCount =
            isFirstCard
                ? 2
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
        DynamicVars.Damage.UpgradeValueBy(
            1m);
    }
}