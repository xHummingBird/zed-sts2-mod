using BaseLib.Extensions;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Common;

public class AssaultAndBattery() : ZedCard(
    1,
    CardType.Attack,
    CardRarity.Common,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(
            7m,
            ValueProp.Move),

        new EnergyVar(1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StaticPower>()
    ];

    protected override bool ShouldGlowGoldInternal =>
        CombatState.HittableEnemies.Any(
            enemy =>
                enemy.HasPower<StaticPower>());

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        bool hasStatic =
            play.Target.HasPower<StaticPower>();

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

        if (hasStatic)
        {
            await PlayerCmd.GainEnergy(
                DynamicVars.Energy.IntValue,
                Owner);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(
            4m);
    }
}