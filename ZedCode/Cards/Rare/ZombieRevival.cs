using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Cards.Rare;

public class ZombieRevival() : ZedCard(
    1,
    CardType.Skill,
    CardRarity.Rare,
    TargetType.Self)
{
    private const string BlockPerLevel =
        "BlockPerLevel";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(5m),

        new CalculationExtraVar(2m),

        new CalculatedBlockVar(ValueProp.Move)
            .WithMultiplier(
                (CardModel card, Creature? _) =>
                    card.Owner
                        .GetRelic<ZedsHeart>()?
                        .SuperReincarnationLevel ?? 0)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.GainBlock(
            Owner.Creature,
            DynamicVars.CalculatedBlock.Calculate(
                play.Target),
            DynamicVars.CalculatedBlock.Props,
            play);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(
            CardKeyword.Retain);
    }
}