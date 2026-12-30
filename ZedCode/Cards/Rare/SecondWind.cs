using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using Zed.ZedCode.Powers;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Cards.Rare;

public class SecondWind() : ZedCard(
    0,
    CardType.Skill,
    CardRarity.Rare,
    TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<OverchargePower>()
    ];

    protected override bool ShouldGlowGoldInternal =>
        OverchargeRelicBase.GetCurrentCharge(
            Owner) >= 3;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        int charge =
            OverchargeRelicBase.GetCurrentCharge(
                Owner);

        if (charge < 3)
            return;

        int consumed =
            await OverchargeRelicBase.ConsumeCharge(
                choiceContext,
                Owner,
                3);

        if (consumed < 3)
            return;

        await PowerCmd.Apply<ExtraTurnPower>(
            choiceContext,
            Owner.Creature,
            1m,
            Owner.Creature,
            null);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(
            CardKeyword.Retain);
    }
}