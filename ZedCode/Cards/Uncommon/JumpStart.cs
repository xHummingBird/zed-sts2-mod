using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Uncommon;

public class JumpStart() : ZedCard(
    1,
    CardType.Skill,
    CardRarity.Uncommon,
    TargetType.Self)
{
    private const string AdditionalCards =
        "AdditionalCards";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(2),

        new DynamicVar(
            AdditionalCards,
            1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<OverchargePower>()
    ];

    protected override bool ShouldGlowGoldInternal =>
        Owner.Creature.HasPower<OverchargePower>();

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        int cards =
            DynamicVars.Cards.IntValue;

        if (Owner.Creature.HasPower<OverchargePower>())
        {
            cards +=
                DynamicVars[AdditionalCards].IntValue;
        }

        await CardPileCmd.Draw(
            choiceContext,
            cards,
            Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars[AdditionalCards]
            .UpgradeValueBy(1m);
    }
}