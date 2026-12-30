using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Zed.ZedCode.Cards.Common;

public class DeathToll() : ZedCard(
    1,
    CardType.Skill,
    CardRarity.Common,
    TargetType.Self)
{
    private const string AdditionalTimes =
        "AdditionalTimes";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(
            6m,
            ValueProp.Move),

        new DynamicVar(
            AdditionalTimes,
            1m)
    ];

    protected override bool ShouldGlowGoldInternal =>
        Owner.Creature.CurrentHp * 2 <
        Owner.Creature.MaxHp;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CommonActions.CardBlock(
            this,
            play);

        if (Owner.Creature.CurrentHp * 2 >=
            Owner.Creature.MaxHp)
        {
            return;
        }

        for (int i = 0;
             i < DynamicVars[AdditionalTimes].IntValue;
             i++)
        {
            await CommonActions.CardBlock(
                this,
                play);
        }
    }

    protected override void OnUpgrade()
    {
        DynamicVars[AdditionalTimes]
            .UpgradeValueBy(1m);
    }
}