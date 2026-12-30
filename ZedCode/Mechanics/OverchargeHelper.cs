using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Mechanics;

public static class OverchargeHelper
{
    public static ThunderFistRelic? GetThunderFistRelic(
        Player player)
    {
        return player.GetRelic<ThunderFistRelic>();
    }
    
    public static ZedsKnuckle? GetZedsKnuckle(
        Player player)
    {
        return player.GetRelic<ZedsKnuckle>();
    }

    public static dynamic? GetOverchargeRelic(Player player)
    {
        return (dynamic?)player.GetRelic<ZedsKnuckle>()
               ?? player.GetRelic<ThunderFistRelic>();
    }

    public static int GetOverchargeAmount(
        Player player)
    {
        OverchargeRelicBase? relic =
            GetOverchargeRelic(player);

        return relic?.GetOverchargeAmountForUI()
               ?? 0;
    }

    public static bool IsOvercharged(
        Player player)
    {
        OverchargeRelicBase? relic =
            GetOverchargeRelic(player);

        return relic?.IsOverchargedForUI()
               ?? false;
    }

    public static async Task GainCharge(
        Player player,
        PlayerChoiceContext? choiceContext,
        int amount = 1,
        CardModel? cardSource = null)
    {
        OverchargeRelicBase? relic =
            GetOverchargeRelic(player);

        if (relic == null)
            return;

        await relic.GainOvercharge(
            choiceContext,
            amount,
            cardSource
        );
    }

    public static async Task FullyOvercharge(
        Player player,
        PlayerChoiceContext? choiceContext,
        CardModel? cardSource = null)
    {
        OverchargeRelicBase? relic =
            GetOverchargeRelic(player);

        if (relic == null)
            return;

        await relic.FullyOvercharge(
            choiceContext,
            cardSource
        );
    }

    public static async Task Discharge(
        Player player,
        PlayerChoiceContext? choiceContext,
        CardModel? cardSource = null)
    {
        OverchargeRelicBase? relic =
            GetOverchargeRelic(player);

        if (relic == null)
            return;

        await relic.DischargeOvercharge(
            choiceContext
        );
    }
}