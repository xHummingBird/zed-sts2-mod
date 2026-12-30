using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Zed.ZedCode.Powers;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Cards.Rare;

public class FastCharging() : ZedCard(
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
            Owner) > 0;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        int charge =
            OverchargeRelicBase.GetCurrentCharge(
                Owner);

        if (charge <= 0)
            return;

        await PlayerCmd.GainEnergy(
            charge,
            Owner);

        await CardPileCmd.Draw(
            choiceContext,
            charge,
            Owner);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(
            CardKeyword.Retain);
    }
}