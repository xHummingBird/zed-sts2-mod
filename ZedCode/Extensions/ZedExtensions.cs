using HarmonyLib;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using Zed.ZedCode.Powers;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Extensions;

public class ZedExtensions
{
    public static class CombatHelpers
    {
        private const string DefaultHitVfxScene =
            "res://Zed/scenes/vfx.tscn";

        private const string DefaultHitVfx = "hit";

        public const string NoHitVfx = "__NONE__";

        public static async Task ZedFakeHit(
            Creature attacker,
            Creature target,
            string? attackSfx = null,
            string? hitSfx = null,
            string? hitVfxScene = DefaultHitVfxScene,
            string? hitVfx = null,
            bool playHitVfx = true)
        {
            if (target == null)
                return;

            if (attackSfx != null)
                SfxCmd.Play(attackSfx);

            if (hitSfx != null)
                SfxCmd.Play(hitSfx);

            var ichigo = attacker.Player.Character as Character.Zed;

            if (playHitVfx && ichigo != null)
            {
                ichigo.PlayVfxOnTarget(
                    target,
                    hitVfxScene ?? DefaultHitVfxScene,
                    hitVfx ?? DefaultHitVfx);
            }

            await CreatureCmd.TriggerAnim(
                target,
                "Hit",
                0f);

            if (target.Monster?.HasHurtSfx == true)
                SfxCmd.Play(target.Monster.HurtSfx);
        }
    }
}