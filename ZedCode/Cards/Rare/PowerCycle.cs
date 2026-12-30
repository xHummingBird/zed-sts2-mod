using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Rare;

public class PowerCycle() : ZedCard(
    0,
    CardType.Skill,
    CardRarity.Rare,
    TargetType.Self)
{
    private const string AdditionalCards =
        "AdditionalCards";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CardsVar(5),

        new DynamicVar(
            AdditionalCards,
            2m)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
    [
        CardKeyword.Exhaust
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
        foreach (CardModel card in
                 PileType.Hand
                     .GetPile(Owner)
                     .Cards
                     .ToList())
        {
            await CardPileCmd.Add(
                card,
                PileType.Draw);
        }

        await CardPileCmd.Shuffle(
            choiceContext,
            Owner);

        int cards =
            DynamicVars.Cards.IntValue;

        if (Owner.Creature.HasPower<OverchargePower>())
        {
            cards +=
                DynamicVars[AdditionalCards]
                    .IntValue;
        }

        await CardPileCmd.Draw(
            choiceContext,
            cards,
            Owner);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(
            CardKeyword.Retain);
    }
}