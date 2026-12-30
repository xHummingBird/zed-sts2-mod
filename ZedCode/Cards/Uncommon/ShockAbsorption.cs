using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Cards.Uncommon;

public class ShockAbsorption() : ZedCard(
    0,
    CardType.Skill,
    CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(
            3m,
            ValueProp.Move)
    ];

    protected override bool ShouldGlowGoldInternal =>
        OverchargeRelicBase
            .GetForPlayer(Owner)?
            .DischargesThisTurn > 0;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        int discharges =
            OverchargeRelicBase
                .GetForPlayer(Owner)?
                .DischargesThisTurn ?? 0;

        for (int i = 0;
             i < discharges;
             i++)
        {
            await CommonActions.CardBlock(
                this,
                play);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(
            1m);
    }
}