using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;

namespace Zed.ZedCode.Cards.Common;

public class CheapShot() : ZedCard(
    1,
    CardType.Attack,
    CardRarity.Common,
    TargetType.AnyEnemy)
{
    protected override bool ShouldGlowGoldInternal =>
        HasPlayedZeroCostCardThisTurn;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(
            5m,
            ValueProp.Move)
    ];

    private bool HasPlayedZeroCostCardThisTurn =>
        CombatManager.Instance
            .History
            .Entries
            .OfType<CardPlayStartedEntry>()
            .Any(entry =>
                entry.CardPlay.Player == Owner &&
                entry.CardPlay.Resources.EnergyValue == 0 &&
                entry.HappenedThisTurn(CombatState));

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
                "res://Zed/sfx/from_tifa/punch_swing_1.wav");

            await Task.Delay(50);

            zed.PlayVfxOnTarget(
                play.Target,
                "res://Zed/scenes/vfx.tscn",
                "hit");

            await CommonActions.CardAttack(
                    this,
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
            await CommonActions.CardAttack(
                    this,
                    play.Target)
                .WithHitFx(
                    null,
                    "res://Zed/sfx/from_killia/punch_normal.mp3")
                .Execute(
                    choiceContext);
        }
    }

    public override Task AfterCardEnteredCombat(
        CardModel card)
    {
        if (card != this)
            return Task.CompletedTask;

        if (HasPlayedZeroCostCardThisTurn)
        {
            ReduceCost();
        }

        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (cardPlay.Player != Owner)
            return Task.CompletedTask;

        if (cardPlay.Resources.EnergyValue != 0)
            return Task.CompletedTask;

        ReduceCost();

        return Task.CompletedTask;
    }

    private void ReduceCost()
    {
        EnergyCost.SetThisTurn(
            0);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(
            2m);
    }
}