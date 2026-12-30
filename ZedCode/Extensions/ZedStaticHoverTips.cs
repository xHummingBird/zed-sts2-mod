using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;

namespace Zed.ZedCode.Extensions;

public class ZedStaticHoverTips
{
    public static readonly IHoverTip Charge = new HoverTip(
        new LocString("static_hover_tips", "ZED_CHARGE.title"),
        new LocString("static_hover_tips", "ZED_CHARGE.description")
    );

    public static readonly IHoverTip SuperReincarnation = new HoverTip(
        new LocString("static_hover_tips", "ZED_SUPER_REINCARNATION.title"),
        new LocString("static_hover_tips", "ZED_SUPER_REINCARNATION.description")
    );
}