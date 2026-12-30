using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Common;

public class ExcessEnergy() : ZedCard(
    0,
    CardType.Skill,
    CardRarity.Common,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new EnergyVar(1)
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
        int energy =
            DynamicVars.Energy.IntValue;

        if (Owner.Creature.HasPower<OverchargePower>())
        {
            energy +=
                DynamicVars.Energy.IntValue;
        }

        await PlayerCmd.GainEnergy(
            energy,
            Owner);
    }

    protected override void OnUpgrade()
    {
        AddKeyword(
            CardKeyword.Retain);
    }
}