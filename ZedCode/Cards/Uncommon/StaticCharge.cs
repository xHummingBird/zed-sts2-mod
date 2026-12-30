using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Uncommon;

public class StaticCharge() : ZedCard(
    1,
    CardType.Skill,
    CardRarity.Uncommon,
    TargetType.Self)
{
    private const string BlockPerStatic =
        "BlockPerStatic";

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new CalculationBaseVar(4m),

        new CalculationExtraVar(2m),

        new CalculatedBlockVar(ValueProp.Move)
            .WithMultiplier(
                (CardModel card, Creature? _) =>
                    card.CombatState?
                        .HittableEnemies
                        .Sum(enemy =>
                            enemy.GetPowerAmount<StaticPower>())
                    ?? 0)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StaticPower>()
    ];

    protected override bool ShouldGlowGoldInternal =>
        GetTotalStatic() > 0;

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

    private int GetTotalStatic()
    {
        return CombatState
            .HittableEnemies
            .Sum(enemy =>
                (int)(
                    enemy.GetPower<StaticPower>()?
                        .Amount ?? 0m));
    }

    protected override void OnUpgrade()
    {
        DynamicVars["CalculationExtra"]
            .UpgradeValueBy(1m);
    }
}