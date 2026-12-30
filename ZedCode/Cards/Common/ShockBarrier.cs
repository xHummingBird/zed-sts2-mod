using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Common;

public class ShockBarrier() : ZedCard(
    2,
    CardType.Skill,
    CardRarity.Common,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(
            12m,
            ValueProp.Move),

        new PowerVar<StaticPower>(
            1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StaticPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ArgumentNullException.ThrowIfNull(
            play.Target,
            nameof(play.Target));

        await CommonActions.CardBlock(
            this,
            play);

        await PowerCmd.Apply<StaticPower>(
            choiceContext,
            play.Target,
            DynamicVars["StaticPower"]
                .BaseValue,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(
            3m);

        DynamicVars["StaticPower"]
            .UpgradeValueBy(
                1m);
    }
}