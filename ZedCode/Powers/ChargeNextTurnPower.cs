using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Powers;

public sealed class ChargeNextTurnPower : ZedPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override async Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner))
            return;

        if (Owner.Player == null)
            return;

        await OverchargeRelicBase.GainOvercharge(
            null,
            Owner.Player,
            (int)Amount);

        await PowerCmd.Remove(
            this);
    }
}