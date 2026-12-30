using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Zed.ZedCode.Character;
using Zed.ZedCode.Extensions;
using Godot;

namespace Zed.ZedCode.Relics;

[Pool(typeof(ZedRelicPool))]
public abstract class ZedRelic : CustomRelicModel
{
    public override string PackedIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".RelicImagePath();

    protected override string PackedIconOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}_outline.png".RelicImagePath();

    protected override string BigIconPath => $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".BigRelicImagePath();
}