using BaseLib.Abstracts;
using BaseLib.Extensions;
using Zed.ZedCode.Extensions;
using Godot;

namespace Zed.ZedCode.Powers;

public abstract class ZedPower : CustomPowerModel
{
    //Loads from Zed/images/powers/your_power.png
    public override string CustomPackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
    public override string CustomBigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigPowerImagePath();
}