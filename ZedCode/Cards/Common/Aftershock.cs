using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Extensions;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Cards.Common;

public class Aftershock()
    : ZedCard(
        0,
        CardType.Attack,
        CardRarity.Common,
        TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DamageVar(9, ValueProp.Move)
    ];
    
    protected override bool ShouldGlowGoldInternal =>
        IsPlayable;

    // =============================================================
    // PLAYABILITY
    // =============================================================

    protected override bool IsPlayable =>
        base.IsPlayable &&
        Owner != null &&
        (
            OverchargeRelicBase.GetForPlayer(Owner)?
                .DischargesThisTurn ?? 0
        ) > 0;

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

                await Task.Delay(100);

                SfxCmd.Play(
                    "res://Zed/sfx/from_killia/charged_thunder (2).wav");

                zed.PlayVfxOnTarget(
                    target,
                    "res://Zed/scenes/vfx.tscn",
                    "discharge");
            }

            await CommonActions.CardAttack(this, target)
                .Execute(choiceContext);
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
        AddKeyword(CardKeyword.Retain);
    }
}