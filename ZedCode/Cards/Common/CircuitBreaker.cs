using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Cards.Common;

public class CircuitBreaker() : ZedCard(
    3,
    CardType.Attack,
    CardRarity.Common,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(
            13m,
            ValueProp.Move)
    ];

    protected override bool ShouldGlowGoldInternal =>
        OverchargeRelicBase.GetCurrentCharge(
            Owner) > 0;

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

    public override bool TryModifyEnergyCostInCombatLate(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (card != this)
            return false;

        int charge =
            OverchargeRelicBase.GetCurrentCharge(
                Owner);

        if (charge <= 0)
            return false;

        modifiedCost = Math.Max(
            0m,
            originalCost - charge);

        return true;
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(
            5m);
    }
}