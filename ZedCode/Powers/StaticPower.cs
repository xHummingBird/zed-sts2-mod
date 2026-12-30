using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Zed.ZedCode.Cards.Uncommon;
using Zed.ZedCode.Relics;

namespace Zed.ZedCode.Powers;

public class StaticPower : ZedPower
{
    private const string DamageDecrease =
        "DamageDecrease";

    public override PowerType Type =>
        PowerType.Debuff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [
        new DynamicVar(
            DamageDecrease,
            0.85m
        )
    ];

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (target == Owner &&
            cardSource is PiercingThunder)
        {
            bool overcharged =
                dealer?.HasPower<OverchargePower>() == true;

            return overcharged
                ? 2m
                : 1.5m;
        }

        if (dealer != Owner)
            return 1m;

        if (!props.IsPoweredAttack())
            return 1m;

        bool hasInsulatedJacket =
            target?.Player?.GetRelic<InsulatedJacket>() != null;

        return hasInsulatedJacket
            ? 0.70m
            : DynamicVars[DamageDecrease].BaseValue;
    }

    public override async Task AfterSideTurnEnd(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side == CombatSide.Enemy)
        {
            await PowerCmd.TickDownDuration(
                this
            );
        }
    }
}