using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using Zed.ZedCode.Powers;

namespace Zed.ZedCode.Cards.Common;

public class WireTransfer() : ZedCard(
    0,
    CardType.Skill,
    CardRarity.Common,
    TargetType.AllEnemies)
{
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new PowerVar<StaticPower>(
            1m)
    ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<StaticPower>(),
        HoverTipFactory.FromPower<OverchargePower>()
    ];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        
            await PowerCmd.Apply<StaticPower>(
                choiceContext,
                CombatState.HittableEnemies,
                DynamicVars["StaticPower"]
                    .BaseValue,
                Owner.Creature,
                this);
        
    }

    protected override void OnUpgrade()
    {
        DynamicVars["StaticPower"].UpgradeValueBy(1m);
    }
}