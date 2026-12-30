using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Combat.History.Entries;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;

namespace Zed.ZedCode.Powers;

public sealed class ReboundPower : ZedPower
{
    private sealed class Data
    {
        public int ZeroCostCardsPlayed;
    }

    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override int DisplayAmount =>
        Math.Max(
            0,
            Amount -
            GetInternalData<Data>()
                .ZeroCostCardsPlayed);

    protected override object InitInternalData()
    {
        return new Data();
    }

    public override Task AfterApplied(
        Creature? applier,
        CardModel? cardSource)
    {
        SetZeroCostCardsPlayed(
            CombatManager.Instance
                .History
                .Entries
                .OfType<CardPlayStartedEntry>()
                .Count(entry =>
                    entry.CardPlay.Player ==
                        Owner.Player &&
                    entry.CardPlay.Resources
                        .EnergyValue == 0 &&
                    entry.HappenedThisTurn(
                        CombatState)));

        return Task.CompletedTask;
    }

    public override CardLocation ModifyCardPlayResultLocation(
        CardModel card,
        bool isAutoPlay,
        ResourceInfo resources,
        CardLocation location)
    {
        if (card.Owner.Creature != Owner)
            return location;

        if (resources.EnergyValue > 0)
            return location;

        if (card.IsDupe)
            return location;

        if (GetInternalData<Data>()
                .ZeroCostCardsPlayed >= Amount)
        {
            return location;
        }

        location.pileType =
            PileType.Hand;

        location.position =
            CardPilePosition.Top;

        location.player =
            Owner.Player;

        return location;
    }

    public override Task AfterModifyingCardPlayResultLocation(
        CardModel card,
        CardLocation location)
    {
        Flash();

        SetZeroCostCardsPlayed(
            GetInternalData<Data>()
                .ZeroCostCardsPlayed + 1);

        return Task.CompletedTask;
    }

    public override Task AfterSideTurnStart(
        CombatSide side,
        IReadOnlyList<Creature> participants,
        ICombatState combatState)
    {
        if (!participants.Contains(Owner))
            return Task.CompletedTask;

        SetZeroCostCardsPlayed(0);

        return Task.CompletedTask;
    }

    private void SetZeroCostCardsPlayed(
        int value)
    {
        GetInternalData<Data>()
            .ZeroCostCardsPlayed = value;

        InvokeDisplayAmountChanged();
    }
}
