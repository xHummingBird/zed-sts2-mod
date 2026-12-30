using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Rare;

public class AllOutAttack() : ZedCard(
    1,
    CardType.Skill,
    CardRarity.Rare,
    TargetType.Self)
{
    private const string StrengthLoss =
        "StrengthLoss";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar(
            StrengthLoss,
            3m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<AllOutAttackPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars[StrengthLoss].BaseValue,
            Owner.Creature,
            this);

        foreach (CardModel card in
                 PileType.Hand
                     .GetPile(Owner)
                     .Cards)
        {
            if (card.Type != CardType.Attack)
                continue;

            if (card.EnergyCost.CostsX)
                continue;

            card.SetToFreeThisTurn();
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars[StrengthLoss]
            .UpgradeValueBy(-1m);
    }
}