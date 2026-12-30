using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Zed.ZedCode.Cards.Ancient;

public class ShockFrenzy() : ZedCard(
    2,
    CardType.Skill,
    CardRarity.Ancient,
    TargetType.Self)
{
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        List<CardModel> cards =
        [
            .. PileType.Draw
                .GetPile(Owner)
                .Cards
                .Where(IsZeroCost),

            .. PileType.Discard
                .GetPile(Owner)
                .Cards
                .Where(IsZeroCost)
        ];

        foreach (CardModel card in cards)
        {
            if (IsUpgraded)
            {
                CardCmd.Upgrade(card);
            }

            await CardPileCmd.Add(
                card,
                PileType.Hand);
        }
    }

    private static bool IsZeroCost(
        CardModel card)
    {
        return
            card.EnergyCost.GetWithModifiers(
                CostModifiers.All) == 0 &&
            !card.EnergyCost.CostsX;
    }

    protected override void OnUpgrade()
    {
    }
}