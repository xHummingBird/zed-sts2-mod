using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Cards.Rare;

public class SuperReincarnator() : ZedCard(
    3,
    CardType.Power,
    CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        ZedsHeart? heart =
            Owner.GetRelic<ZedsHeart>();

        if (heart == null)
            return;

        int strength =
            heart.SuperReincarnationLevel;

        if (strength <= 0)
            return;

        await PowerCmd.Apply<StrengthPower>(
            choiceContext,
            Owner.Creature,
            strength,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}