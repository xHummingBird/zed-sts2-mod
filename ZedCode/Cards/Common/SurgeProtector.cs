using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Cards.Common;

public class SurgeProtector() : ZedCard(
    2,
    CardType.Skill,
    CardRarity.Common,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(
            10m,
            ValueProp.Move)
    ];

    protected override bool ShouldGlowGoldInternal =>
        HasDischargedThisTurn;

    private bool HasDischargedThisTurn =>
        OverchargeRelicBase
            .GetForPlayer(Owner)?
            .DischargesThisTurn > 0;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(
            this,
            play);
    }

    public override Task AfterCardEnteredCombat(
        CardModel card)
    {
        if (card != this)
            return Task.CompletedTask;

        if (!HasDischargedThisTurn)
            return Task.CompletedTask;

        ReduceCost();

        return Task.CompletedTask;
    }

    public void OnDischargePerformed()
    {
        ReduceCost();
    }

    private void ReduceCost()
    {
        EnergyCost.SetThisTurn(
            0);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(
            3m);
    }
}