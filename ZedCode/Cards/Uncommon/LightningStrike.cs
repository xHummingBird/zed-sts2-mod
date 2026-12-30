using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Uncommon;

public class LightningStrike()
    : ZedCard(
        2,
        CardType.Attack,
        CardRarity.Uncommon,
        TargetType.RandomEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(4, ValueProp.Move),
        new HitCountVar(4),
        new IntVar("AdditionalHits", 1)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<OverchargePower>()
    ];

    protected override bool ShouldGlowGoldInternal =>
        Owner?.Creature.HasPower<OverchargePower>() == true;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        var ownerCreature = Owner?.Creature;

        bool overcharged =
            ownerCreature?.HasPower<OverchargePower>() == true;

        int hitCount =
            DynamicVars.HitCount.IntValue;

        if (overcharged)
        {
            hitCount +=
                DynamicVars["AdditionalHits"].IntValue;
        }

        if (ownerCreature != null &&
            Owner?.Character is Character.Zed zed &&
            CombatState.HittableEnemies.Count > 0)
        {
            AudioHelper.PlayRandomPhrase();

            zed.PlayAnimation(
                ownerCreature,
                "cast");

            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .WithHitCount(hitCount)
                .FromCard(this, play)
                .TargetingRandomOpponents(CombatState)
                .WithNoAttackerAnim()
                .WithWaitBeforeHit(0.1f, 0.1f)
                .WithHitVfxNode(target =>
                {
                    SfxCmd.Play(
                        "res://Zed/sfx/from_killia/charged_thunder (2).wav");

                    zed.PlayVfxOnTarget(
                        target,
                        "res://Zed/scenes/vfx.tscn",
                        "discharge");

                    return null;
                })
                .Execute(choiceContext);
        }
        else
        {
            await DamageCmd.Attack(
                    DynamicVars.Damage.BaseValue)
                .WithHitCount(hitCount)
                .FromCard(this, play)
                .TargetingRandomOpponents(CombatState)
                .Execute(choiceContext);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.HitCount.UpgradeValueBy(1);
        DynamicVars["AdditionalHits"].UpgradeValueBy(1);
    }
}