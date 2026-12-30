using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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

namespace Zed.ZedCode.Cards.Rare;

public class LightningVortex()
    : ZedCard(
        0,
        CardType.Attack,
        CardRarity.Rare,
        TargetType.AllEnemies)
{
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(5, ValueProp.Move)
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
            ResolveEnergyXValue() + (overcharged ? 1 : 0);

        if (hitCount <= 0)
            return;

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
                    "cast");

                await DamageCmd.Attack(
                        DynamicVars.Damage.BaseValue)
                    .WithHitCount(hitCount)
                    .FromCard(this, play)
                    .TargetingAllOpponents(CombatState)
                    .WithNoAttackerAnim()
                    .WithWaitBeforeHit(0f, 0.1f)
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
                    .TargetingAllOpponents(CombatState)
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
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}