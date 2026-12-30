using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Powers;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Cards.Common;

public class LiveWire() : ZedCard(
    1,
    CardType.Skill,
    CardRarity.Common,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new BlockVar(
            7m,
            ValueProp.Move),

        new HitCountVar(
            1)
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
        await CommonActions.CardBlock(
            this,
            play);

        if (!Owner.Creature.HasPower<OverchargePower>())
            return;

        OverchargePower? overcharge =
            Owner.Creature
                .GetPower<OverchargePower>();

        await overcharge.PerformDischarge(
            choiceContext,
            DynamicVars.HitCount.IntValue,
            this);

        await OverchargeRelicBase.ConsumeCharge(
            choiceContext,
            Owner,
            1);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.HitCount.UpgradeValueBy(
            1m);
    }
}