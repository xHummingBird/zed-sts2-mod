using MegaCrit.Sts2.Core.Entities.Powers;

namespace Zed.ZedCode.Powers;

public sealed class FeedbackLoopPower : ZedPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;
}