using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Common;

public class BadConduct() : ZedCard(
    1,
    CardType.Skill,
    CardRarity.Common,
    TargetType.Self)
{
    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StaticPower>()
    ];

    protected override bool ShouldGlowGoldInternal =>
        GetTotalStatic() > 0;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        int cards =
            GetTotalStatic();

        if (cards <= 0)
            return;

        await CardPileCmd.Draw(
            choiceContext,
            cards,
            Owner);
    }

    private int GetTotalStatic()
    {
        return CombatState
            .HittableEnemies
            .Sum(enemy =>
                (int)(
                    enemy.GetPower<StaticPower>()?
                        .Amount ?? 0m));
    }

    protected override void OnUpgrade()
    {
        RemoveKeyword(
            CardKeyword.Exhaust);
    }
}