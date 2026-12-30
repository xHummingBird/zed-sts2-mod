using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;

namespace Zed.ZedCode.Powers;

public sealed class HyperactivePower : ZedPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override decimal ModifyHandDraw(
        Player player,
        decimal count)
    {
        if (player != Owner.Player)
            return count;

        return count + Amount;
    }
}