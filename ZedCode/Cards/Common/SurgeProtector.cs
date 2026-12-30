using System.Collections.Generic;
using System.Threading.Tasks;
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

    private bool HasDischargedThisTurn =>
        OverchargeRelicBase
            .GetForPlayer(Owner)?
            .DischargesThisTurn > 0;

    protected override bool ShouldGlowGoldInternal =>
        HasDischargedThisTurn;

    public override bool TryModifyEnergyCostInCombatLate(
        CardModel card,
        decimal originalCost,
        out decimal modifiedCost)
    {
        modifiedCost = originalCost;

        if (card != this)
            return false;

        if (!HasDischargedThisTurn)
            return false;

        modifiedCost = 0m;
        return true;
    }

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(
            this,
            play);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(
            3m);
    }
}