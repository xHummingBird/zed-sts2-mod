using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Rare;

public class BoltHandCrusher()
    : ZedCard(
        2,
        CardType.Attack,
        CardRarity.Rare,
        TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(26, ValueProp.Move),
        new CardsVar(2)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<OverchargePower>()
    ];

    protected override bool ShouldGlowGoldInternal =>
        Owner?.Creature.HasPower<OverchargePower>() == true;

    // =============================================================
    // PLAYABILITY
    // =============================================================

    protected override bool IsPlayable =>
        base.IsPlayable &&
        (
            Owner?.Creature.HasPower<OverchargePower>() == true ||
            (
                Owner != null &&
                PileType.Hand.GetPile(Owner)
                    .Cards
                    .Count(card => card != this) >=
                DynamicVars.Cards.IntValue
            )
        );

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

        bool overcharged =
            ownerCreature?.HasPower<OverchargePower>() == true;

        // =========================================================
        // EXHAUST SELECTION
        // =========================================================

        if (!overcharged)
        {
            List<CardModel> selectedCards =
                (await CardSelectCmd.FromHand(
                    prefs: new CardSelectorPrefs(
                        SelectionScreenPrompt,
                        DynamicVars.Cards.IntValue,
                        DynamicVars.Cards.IntValue),
                    context: choiceContext,
                    player: Owner,
                    filter: card => card != this,
                    source: this))
                .ToList();

            foreach (CardModel card in selectedCards)
            {
                await CardCmd.Exhaust(
                    choiceContext,
                    card);
            }
        }
        else
        {
            // Optional Exhaust: choose 0, 1, or 2 cards.
            List<CardModel> selectedCards =
                (await CardSelectCmd.FromHand(
                    prefs: new CardSelectorPrefs(
                        SelectionScreenPrompt,
                        0,
                        DynamicVars.Cards.IntValue),
                    context: choiceContext,
                    player: Owner,
                    filter: card => card != this,
                    source: this))
                .ToList();

            foreach (CardModel card in selectedCards)
            {
                await CardCmd.Exhaust(
                    choiceContext,
                    card);
            }
        }

        // =========================================================
        // ATTACK ANIMATION
        // =========================================================

        ulong netId =
            RunManager.Instance.NetService.NetId;

        CenterCardCinematic.Start(netId);

        try
        {
            if (ownerCreature != null &&
                Owner?.Character is Character.Zed zed)
            {
                AudioHelper.PlayRandomPhrase();

                zed.PlayAnimation(
                    ownerCreature,
                    "thunder_rush");

                await Task.Delay(133);

                SfxCmd.Play(
                    "res://Zed/sfx/from_killia/charge_thunder (2).wav");

                await Task.Delay(267);

                SfxCmd.Play(
                    "res://Zed/sfx/from_killia/charge_thunder (1).wav");

                zed.DashTo(
                    ownerCreature,
                    target,
                    0.2f,
                    250f,
                    false,
                    "thunder_rush");

                await Task.Delay(150);

                SfxCmd.Play(
                    "res://Zed/sfx/from_tifa/punch_swing_1.wav");

                await Task.Delay(50);

                zed.PlayVfxOnTarget(
                    target,
                    "res://Zed/scenes/vfx.tscn",
                    "thunder_rush_hit");

                await CommonActions.CardAttack(this, target)
                    .WithHitFx(
                        null,
                        "res://Zed/sfx/from_tifa/punch_hit_hard.wav")
                    .Execute(choiceContext);

                await zed.Retreat(
                    ownerCreature,
                    duration: 0.2f);
            }
            else
            {
                await CommonActions.CardAttack(this, target)
                    .WithHitFx(
                        null,
                        "res://Zed/sfx/from_killia/punch_normal.mp3")
                    .Execute(choiceContext);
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
        DynamicVars.Damage.UpgradeValueBy(8);
    }
}