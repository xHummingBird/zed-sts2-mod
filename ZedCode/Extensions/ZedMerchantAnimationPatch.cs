using System.Collections.Generic;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Extensions;

[HarmonyPatch(
    typeof(NMerchantRoom),
    nameof(NMerchantRoom._Ready))]
public static class ZedMerchantAnimationPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        NMerchantRoom __instance)
    {
        var playersField = AccessTools.Field(
            typeof(NMerchantRoom),
            "_players");

        if (playersField?.GetValue(__instance)
            is not List<Player> players)
        {
            return;
        }

        var visuals = __instance.PlayerVisuals;

        int count = System.Math.Min(
            players.Count,
            visuals.Count);

        for (int i = 0; i < count; i++)
        {
            Player player = players[i];

            if (player.Character
                is not Character.Zed)
            {
                continue;
            }

            bool isTransformed =
                player.GetRelic<ZedsHeart>()?
                    .IsTransformed == true;

            var animPlayer =
                visuals[i].GetNodeOrNull<AnimationPlayer>(
                    "AnimationPlayer");

            if (animPlayer == null)
                continue;

            string animationName =
                isTransformed
                    ? "merchant_sr"
                    : "merchant_normal";

            if (animPlayer.HasAnimation(animationName))
            {
                animPlayer.Play(animationName);
            }
        }
    }
}