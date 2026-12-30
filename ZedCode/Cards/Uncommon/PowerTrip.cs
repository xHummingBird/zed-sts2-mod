using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using Zed.ZedCode.Powers;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Cards.Uncommon;

public class PowerTrip() : ZedCard(
    0,
    CardType.Skill,
    CardRarity.Uncommon,
    TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<OverchargePower>(),
        HoverTipFactory.FromPower<StrengthPower>()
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

        await PowerCmd.Apply<PowerTripPower>(
            choiceContext,
            Owner.Creature,
            charge,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(
            CardKeyword.Exhaust);
    }
}