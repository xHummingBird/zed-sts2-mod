using MegaCrit.Sts2.Core.Entities.Players;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Mechanics;

public static class SuperReincarnationManager
{
    private static ZedsHeart? GetZedsHeart(
        Player player)
    {
        return player.GetRelic<ZedsHeart>();
    }

    public static int GetLevel(
        Player player)
    {
        return GetZedsHeart(player)?
            .SuperReincarnationLevel ?? 0;
    }

    public static int GetMaxLevel(
        Player player)
    {
        return GetZedsHeart(player)?
            .MaxSuperReincarnationLevel ?? 10;
    }

    public static bool IsMaxLevel(
        Player player)
    {
        ZedsHeart? relic =
            GetZedsHeart(player);

        return relic != null &&
               relic.IsMaxSuperReincarnationLevel;
    }

    public static bool CanSuperReincarnate(
        Player player)
    {
        return GetZedsHeart(player)?
            .CanSuperReincarnate ?? false;
    }
}