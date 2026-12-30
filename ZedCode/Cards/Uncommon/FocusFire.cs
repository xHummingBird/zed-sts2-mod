using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Uncommon;

public class FocusFire() : ZedCard(
    0,
    CardType.Skill,
    CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<StaticPower>(
            1m),

        new PowerVar<VulnerablePower>(
            1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StaticPower>(),
        HoverTipFactory.FromPower<VulnerablePower>()
    ];

    protected override bool ShouldGlowGoldInternal =>
        CombatState.HittableEnemies.Count() == 1;

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        if (play.Target == null)
            return;

        int multiplier =
            CombatState.HittableEnemies.Count() == 1
                ? IsUpgraded ? 3 : 2
                : 1;

        await PowerCmd.Apply<StaticPower>(
            choiceContext,
            play.Target,
            DynamicVars["StaticPower"].BaseValue *
            multiplier,
            Owner.Creature,
            this);

        await PowerCmd.Apply<VulnerablePower>(
            choiceContext,
            play.Target,
            DynamicVars.Vulnerable.BaseValue *
            multiplier,
            Owner.Creature,
            this);
    }

    protected override void OnUpgrade()
    {
    }
}