using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Extensions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Zed.ZedCode.Cards.Common;

public class LuckyDraw() : ZedCard(
    1,
    CardType.Skill,
    CardRarity.Common,
    TargetType.Self)
{
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        CardModel? card =
            PileType.Draw
                .GetPile(Owner)
                .Cards
                .Where(card =>
                    card.EnergyCost.GetWithModifiers(
                        CostModifiers.All) == 0 &&
                    !card.EnergyCost.CostsX &&
                    !card.Keywords.Contains(
                        CardKeyword.Unplayable))
                .ToList()
                .StableShuffle(
                    Owner.RunState
                        .Rng
                        .CombatCardSelection)
                .FirstOrDefault();

        if (card == null)
            return;

        if (IsUpgraded)
        {
            CardCmd.Upgrade(
                card);
        }

        await CardCmd.AutoPlay(
            choiceContext,
            card,
            null);
    }

    protected override void OnUpgrade()
    {
    }
}