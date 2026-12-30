using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Uncommon;

public class Rebound() : ZedCard(
    2,
    CardType.Power,
    CardRarity.Uncommon,
    TargetType.Self)
{

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<ReboundPower>(
            1m)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await PowerCmd.Apply<ReboundPower>(
            choiceContext,
            Owner.Creature,
            DynamicVars["ReboundPower"].BaseValue,
            Owner.Creature,
            this);
    }
    
    protected override void OnUpgrade()
    {
        AddKeyword(CardKeyword.Innate);
    }
}