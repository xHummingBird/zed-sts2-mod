using BaseLib.Abstracts;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using Zed.ZedCode.Cards.Rare;
using Zed.ZedCode.Extensions;

namespace Zed.ZedCode.Powers;

public sealed class AllOutAttackPower :
    TemporaryStrengthPower,
    ICustomPower
{
    public override AbstractModel OriginModel =>
        ModelDb.Card<AllOutAttack>();

    protected override bool IsPositive =>
        false;

    public string? CustomPackedIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png"
            .BigPowerImagePath();

    public string? CustomBigIconPath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png"
            .BigPowerImagePath();

    public string? CustomBigBetaIconPath =>
        null;
}