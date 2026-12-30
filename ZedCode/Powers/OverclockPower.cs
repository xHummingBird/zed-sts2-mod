using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Powers;

public sealed class OverclockPower : ZedPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (!participants.Contains(Owner))
            return;

        if (Owner.Player != null)
        {
            await OverchargeRelicBase
                .ConsumeAllCharge(
                    choiceContext,
                    Owner.Player);
        }

        await PowerCmd.Remove(
            this);
    }
}