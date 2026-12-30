using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Cards.Common;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Powers;

public sealed class OverchargePower : ZedPower
{
    private sealed class Data
    {
        public CardModel? Card;
    }

    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override object InitInternalData()
    {
        return new Data();
    }
    
    public override async Task AfterApplied(
        Creature? applier,
        CardModel? cardSource)
    {
        if (Owner.Player == null)
            return;

        var bow = Owner.Player.GetRelic<BiekosBow>();

        if (bow == null)
            return;

        bow.Flash();

        await CreatureCmd.GainBlock(
            Owner,
            5m,
            ValueProp.Unpowered,
            null
        );
    }


    public override Task BeforeCardPlayed(
        CardPlay cardPlay)
    {
        Data internalData =
            GetInternalData<Data>();

        internalData.Card = null;

        if (cardPlay.Card.Owner != Owner.Player)
            return Task.CompletedTask;

        if (cardPlay.Card.Type != CardType.Attack)
            return Task.CompletedTask;

        internalData.Card =
            cardPlay.Card;

        return Task.CompletedTask;
    }

    public override async Task AfterAttack(
        PlayerChoiceContext choiceContext,
        AttackCommand command)
    {
        Data internalData =
            GetInternalData<Data>();

        CardModel? card =
            internalData.Card;

        if (card == null)
            return;

        if (command.Attacker != Owner)
            return;

        if (command.ModelSource != card)
            return;

        if (!command.DamageProps.IsPoweredAttack())
            return;

        int hitCount =
            GetAutomaticDischargeHitCount(
                card);

        await PerformDischarge(
            choiceContext,
            hitCount,
            card);
    }

    public override Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        Data internalData =
            GetInternalData<Data>();

        if (internalData.Card ==
            cardPlay.Card)
        {
            internalData.Card = null;
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Performs Discharge the specified number of times.
    ///
    /// Each hit-count iteration is treated as one complete Discharge,
    /// regardless of how many enemies are damaged.
    ///
    /// This method does not consume Charge. Automatic Charge consumption
    /// after an Attack card remains the responsibility of
    /// OverchargeRelicBase.AfterCardPlayed.
    /// </summary>
    public async Task PerformDischarge(
        PlayerChoiceContext choiceContext,
        int hitCount = 1,
        CardModel? cardSource = null)
    {
        if (hitCount <= 0)
            return;

        if (Owner.Player?.Character
            is not Character.Zed zed)
        {
            return;
        }

        OverchargeRelicBase? relic =
            OverchargeRelicBase.GetForPlayer(
                Owner.Player);

        for (int hit = 0;
             hit < hitCount;
             hit++)
        {
            /*
             * Re-evaluate valid targets before each Discharge.
             *
             * If an earlier Discharge kills an enemy, the next
             * Discharge will not target that enemy.
             */
            var targets =
                CombatState.HittableEnemies
                    .ToList();

            if (targets.Count == 0)
                return;

            /*
             * Record once per complete Discharge, not once per enemy.
             *
             * PerformDischarge(..., 2) therefore records exactly
             * two Discharges.
             */
            relic?.RecordDischarge();

            var damage =
                GetDischargeDamage(
                    cardSource);

            SfxCmd.Play(
                "res://Zed/sfx/from_killia/" +
                "charged_thunder (2).wav"
            );

            foreach (var target in targets)
            {
                var finalDamage =
                    damage;

                if (target.HasPower<StaticPower>())
                {
                    bool hasThunderFist =
                        Owner.Player?.GetRelic<ThunderFistRelic>() != null;

                    finalDamage *= hasThunderFist ? 3m : 2m;
                }

                zed.PlayVfxOnTarget(
                    target,
                    "res://Zed/scenes/vfx.tscn",
                    "discharge"
                );

                await CreatureCmd.Damage(
                    choiceContext,
                    target,
                    finalDamage,
                    ValueProp.Unpowered,
                    Owner
                );
            }
        }
    }

    /// <summary>
    /// Calculates the damage dealt by each Discharge before
    /// target-specific modifiers such as Static.
    /// </summary>
    private decimal GetDischargeDamage(
        CardModel? cardSource)
    {
        var damage = Amount;

        damage +=
            Owner.GetPowerAmount<FeedbackLoopPower>();
       
        var heart =
            Owner.Player?.GetRelic<ZedsHeart>();

        if (heart?.SuperReincarnationLevel >= 7)
        {
            damage += 1;
        }

        if (Owner.HasPower<PowerSurgePower>())
        {
            damage *= 2;
        }

        return damage;
    }

    /// <summary>
    /// Determines how many times a specific Attack card performs
    /// Discharge.
    ///
    /// Regular Attack cards perform Discharge once.
    /// </summary>
    private static int GetAutomaticDischargeHitCount(
        CardModel card)
    {
        if (card is ChainLightning)
            return 2;

        return 1;
    }
}