using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.ValueProps;

namespace Zed.ZedCode.Powers;

public sealed class RetributionPower : ZedPower
{
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override decimal ModifyDamageAdditive(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay)
    {
        if (dealer != Owner)
            return 0m;

        if (!props.IsPoweredAttack())
            return 0m;

        if (cardSource == null)
            return 0m;

        if (cardSource.EnergyCost.CostsX)
            return 0m;

        if (cardSource.EnergyCost.GetWithModifiers(
                CostModifiers.All) != 0)
        {
            return 0m;
        }

        decimal bonus =
            Amount;

        RoomType? roomType =
            Owner.Player?
                .RunState
                .CurrentRoom?
                .RoomType;

        if (roomType is
            RoomType.Elite or
            RoomType.Boss)
        {
            bonus *= 2m;
        }

        return bonus;
    }
}